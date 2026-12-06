using System.Globalization;
using System.Text;
using Sis_Gest_Sali_Echip_Backend.Models;
using Sis_Gest_Sali_Echip_Backend.Services.SInterface;

namespace Sis_Gest_Sali_Echip_Backend.Services
{
    public class IcsBuilder : IIcsBuilder
    {
        private const string TzId = "Europe/Bucharest";
        private const string LocalFormat = "yyyyMMdd'T'HHmmss";
        private const string UtcFormat = "yyyyMMdd'T'HHmmss'Z'";

        private static readonly TimeZoneInfo Tz = TimeZoneInfo.FindSystemTimeZoneById(TzId);

        // Zile libere legale din semestrul I 2026-2027: luni 30 noiembrie, marți 1 decembrie 2026
        private static readonly DateTime[] Holidays =
        {
            new(2026, 11, 30),
            new(2026, 12, 1)
        };

        private const string VTimezone =
            "BEGIN:VTIMEZONE\r\n" +
            "TZID:Europe/Bucharest\r\n" +
            "BEGIN:STANDARD\r\n" +
            "DTSTART:19701025T040000\r\n" +
            "TZOFFSETFROM:+0300\r\n" +
            "TZOFFSETTO:+0200\r\n" +
            "RRULE:FREQ=YEARLY;BYDAY=-1SU;BYMONTH=10\r\n" +
            "END:STANDARD\r\n" +
            "BEGIN:DAYLIGHT\r\n" +
            "DTSTART:19700329T030000\r\n" +
            "TZOFFSETFROM:+0200\r\n" +
            "TZOFFSETTO:+0300\r\n" +
            "RRULE:FREQ=YEARLY;BYDAY=-1SU;BYMONTH=3\r\n" +
            "END:DAYLIGHT\r\n" +
            "END:VTIMEZONE\r\n";

        public string Build(IEnumerable<ScheduleEntry> entries, DateTime semesterStart, DateTime semesterEnd, string calendarName)
        {
            var sb = new StringBuilder();
            sb.Append("BEGIN:VCALENDAR\r\n");
            sb.Append("VERSION:2.0\r\n");
            sb.Append("PRODID:-//SGSE USV//Orar//RO\r\n");
            sb.Append("CALSCALE:GREGORIAN\r\n");
            sb.Append("METHOD:PUBLISH\r\n");
            sb.Append($"X-WR-CALNAME:{Escape(calendarName)}\r\n");
            sb.Append($"X-WR-TIMEZONE:{TzId}\r\n");
            sb.Append(VTimezone);

            foreach (var entry in entries)
                AppendEvent(sb, entry, semesterStart, semesterEnd);

            sb.Append("END:VCALENDAR\r\n");
            return sb.ToString();
        }


        private static void AppendEvent(StringBuilder sb, ScheduleEntry e, DateTime semesterStart, DateTime semesterEnd)
        {
            var first = FirstOccurrence(semesterStart, e.WeekDay);
            if (first > semesterEnd)
                return;

            // UNTIL trebuie exprimat în UTC, deoarece DTSTART are fus orar
            var untilLocal = semesterEnd.Date.AddDays(1).AddSeconds(-1);
            var until = TimeZoneInfo.ConvertTimeToUtc(untilLocal, Tz);

            sb.Append("BEGIN:VEVENT\r\n");
            sb.Append($"UID:schedule-{e.ScheduleEntryId}@sgse.usv.ro\r\n");
            sb.Append($"DTSTAMP:{DateTime.UtcNow.ToString(UtcFormat, CultureInfo.InvariantCulture)}\r\n");
            sb.Append($"DTSTART;TZID={TzId}:{Local(first.Add(e.StartTime))}\r\n");
            sb.Append($"DTEND;TZID={TzId}:{Local(first.Add(e.EndTime))}\r\n");
            sb.Append($"RRULE:FREQ=WEEKLY;UNTIL={until.ToString(UtcFormat, CultureInfo.InvariantCulture)}\r\n");

            foreach (var holiday in Holidays)
            {
                if (holiday.DayOfWeek == first.DayOfWeek && holiday >= first && holiday <= semesterEnd)
                    sb.Append($"EXDATE;TZID={TzId}:{Local(holiday.Add(e.StartTime))}\r\n");
            }

            sb.Append($"SUMMARY:{Escape(e.Subject)} ({Escape(e.Room.Resource.Name)})\r\n");
            sb.Append($"LOCATION:{Escape(e.Room.Resource.Name)}\r\n");
            sb.Append($"DESCRIPTION:{Escape("Cadru didactic: " + e.Teacher.User.Name)}\r\n");
            sb.Append("END:VEVENT\r\n");
        }

        // Prima dată din semestru care cade în ziua săptămânii cerută (1 = luni ... 7 = duminică)
        private static DateTime FirstOccurrence(DateTime semesterStart, int weekDay)
        {
            var mondayBased = ((int)semesterStart.DayOfWeek + 6) % 7 + 1;
            var diff = (weekDay - mondayBased + 7) % 7;
            return semesterStart.Date.AddDays(diff);
        }

        private static string Local(DateTime value) =>
            value.ToString(LocalFormat, CultureInfo.InvariantCulture);

        private static string Escape(string value) =>
            value.Replace("\\", "\\\\")
                 .Replace(";", "\\;")
                 .Replace(",", "\\,")
                 .Replace("\n", "\\n");
    }
}