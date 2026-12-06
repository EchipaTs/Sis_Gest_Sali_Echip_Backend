using Sis_Gest_Sali_Echip_Backend.Models;

namespace Sis_Gest_Sali_Echip_Backend.Services.SInterface
{
    public interface IIcsBuilder
    {
        string Build(IEnumerable<ScheduleEntry> entries, DateTime semesterStart, DateTime semesterEnd, string calendarName);
    }
}