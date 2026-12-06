using Sis_Gest_Sali_Echip_Backend.Models;
using Sis_Gest_Sali_Echip_Backend.Repositories.Interface;
using Sis_Gest_Sali_Echip_Backend.Services.SInterface;

namespace Sis_Gest_Sali_Echip_Backend.Services
{
    public class ScheduleService : IScheduleService
    {
        private const int ExpectedColumns = 7;

        private readonly IScheduleRepository _scheduleRepository;
        private readonly IUserRepository _userRepository;
        private readonly IRoomRepository _roomRepository;
        private readonly ISemesterCalendar _semesterCalendar;
        private readonly IIcsBuilder _icsBuilder;

        public ScheduleService(
           IScheduleRepository scheduleRepository,
           IUserRepository userRepository,
           IRoomRepository roomRepository,
           ISemesterCalendar semesterCalendar,
           IIcsBuilder icsBuilder)
        {
            _scheduleRepository = scheduleRepository;
            _userRepository = userRepository;
            _roomRepository = roomRepository;
            _semesterCalendar = semesterCalendar;
            _icsBuilder = icsBuilder;
        }

        public async Task<ScheduleImportResult> ImportAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("Fișierul este gol.");

            var lines = await ReadLinesAsync(file);
            if (lines.Count < 2)
                throw new ArgumentException("Fișierul trebuie să conțină antetul și cel puțin o linie cu date.");

            var errors = new List<ScheduleImportError>();
            var accepted = new List<ScheduleEntry>();

            // Linia 1 este antetul, deci datele încep de la linia 2
            for (var i = 1; i < lines.Count; i++)
            {
                var lineNumber = i + 1;
                var line = lines[i].Trim();
                if (line.Length == 0)
                    continue;

                var entry = await ParseLineAsync(line, lineNumber, errors);
                if (entry == null)
                    continue;

                // Conflict cu o linie anterioară din același fișier
                if (accepted.Any(a => Overlaps(a, entry)))
                {
                    errors.Add(new ScheduleImportError(lineNumber,
                        "Intervalul se suprapune cu o linie anterioară din fișier."));
                    continue;
                }

                // Conflict cu orarul deja salvat
                if (await _scheduleRepository.HasOverlapAsync(
                        entry.RoomId, entry.TeacherUserId, entry.Semester, entry.WeekDay, entry.StartTime, entry.EndTime))
                {
                    errors.Add(new ScheduleImportError(lineNumber,
                        "Sala sau profesorul are deja o oră în acest interval."));
                    continue;
                }

                accepted.Add(entry);
            }

            // Tot-sau-nimic: dacă există erori, nu salvăm nimic
            if (errors.Count > 0)
                return new ScheduleImportResult(0, errors);

            await _scheduleRepository.AddRangeAsync(accepted);
            return new ScheduleImportResult(accepted.Count, errors);
        }

        private async Task<ScheduleEntry?> ParseLineAsync(string line, int lineNumber, List<ScheduleImportError> errors)
        {
            void Fail(string message) => errors.Add(new ScheduleImportError(lineNumber, message));

            var c = line.Split(';');
            if (c.Length != ExpectedColumns)
            {
                Fail($"Linia are {c.Length} coloane, trebuie {ExpectedColumns}.");
                return null;
            }

            var email = c[0].Trim().ToLowerInvariant();
            var subject = c[1].Trim();
            var roomName = c[2].Trim();
            var semester = c[6].Trim();

            var dayOk = int.TryParse(c[3].Trim(), out var weekDay) && weekDay >= 1 && weekDay <= 7;
            if (!dayOk)
                Fail("Ziua trebuie să fie un număr între 1 (luni) și 7 (duminică).");

            var startOk = TimeSpan.TryParseExact(c[4].Trim(), @"hh\:mm", null, out var start);
            var endOk = TimeSpan.TryParseExact(c[5].Trim(), @"hh\:mm", null, out var end);
            if (!startOk || !endOk)
                Fail("Orele trebuie să fie în formatul HH:mm.");
            else if (end <= start)
                Fail("Ora de sfârșit trebuie să fie după ora de început.");

            if (subject.Length == 0)
                Fail("Disciplina este obligatorie.");
            if (semester.Length == 0)
                Fail("Semestrul este obligatoriu.");

            var teacher = await _userRepository.GetByEmailAsync(email);
            if (teacher?.Teacher == null)
                Fail($"Profesorul {email} nu există sau nu are rol de cadru didactic.");

            var room = await _roomRepository.GetByNameAsync(roomName);
            if (room == null)
                Fail($"Sala {roomName} nu există.");

            // Dacă a apărut vreo eroare pe această linie, nu continuăm
            if (errors.Any(e => e.Line == lineNumber))
                return null;

            return new ScheduleEntry
            {
                TeacherUserId = teacher!.UserId,
                RoomId = room!.ResourceId,
                Subject = subject,
                Semester = semester,
                WeekDay = weekDay,
                StartTime = start,
                EndTime = end
            };
        }

        private static bool Overlaps(ScheduleEntry a, ScheduleEntry b) =>
            a.Semester == b.Semester &&
            a.WeekDay == b.WeekDay &&
            a.StartTime < b.EndTime &&
            a.EndTime > b.StartTime &&
            (a.RoomId == b.RoomId || a.TeacherUserId == b.TeacherUserId);

        private static async Task<List<string>> ReadLinesAsync(IFormFile file)
        {
            using var reader = new StreamReader(file.OpenReadStream());
            var content = await reader.ReadToEndAsync();
            return content.Split('\n').ToList();
        }

        public async Task<string?> ExportTeacherCalendarAsync(int userId, string semester)
        {
            var teacher = await _userRepository.GetByIdAsync(userId);
            if (teacher?.Teacher == null)
                return null;

            var (start, end) = _semesterCalendar.GetRange(semester);
            var entries = await _scheduleRepository.GetByTeacherAsync(userId, semester);
            return _icsBuilder.Build(entries, start, end, $"Orar {teacher.Name} {semester}");
        }

        public async Task<string?> ExportRoomCalendarAsync(int roomId, string semester)
        {
            var room = await _roomRepository.GetByIdAsync(roomId);
            if (room == null)
                return null;

            var (start, end) = _semesterCalendar.GetRange(semester);
            var entries = await _scheduleRepository.GetByRoomAsync(roomId, semester);
            return _icsBuilder.Build(entries, start, end, $"Orar sala {room.Resource.Name} {semester}");
        }
    }
}