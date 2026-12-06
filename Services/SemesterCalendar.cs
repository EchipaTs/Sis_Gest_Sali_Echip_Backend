using Sis_Gest_Sali_Echip_Backend.Services.SInterface;

namespace Sis_Gest_Sali_Echip_Backend.Services
{
    public class SemesterCalendar : ISemesterCalendar
    {
        private static readonly Dictionary<string, (DateTime Start, DateTime End)> Semesters = new()
        {
            ["2026-1"] = (new DateTime(2026, 9, 28), new DateTime(2026, 12, 24)),
            ["2027-2"] = (new DateTime(2027, 2, 22), new DateTime(2027, 4, 29)),
        };

        public (DateTime Start, DateTime End) GetRange(string semester)
        {
            if (!Semesters.TryGetValue(semester, out var range))
                throw new ArgumentException(
                    $"Semestrul '{semester}' nu este configurat. Valori acceptate: {string.Join(", ", Semesters.Keys)}.");

            return range;
        }
    }
}