using Sis_Gest_Sali_Echip_Backend.Models;

namespace Sis_Gest_Sali_Echip_Backend.Services.SInterface
{
    public interface IScheduleService
    {
        Task<ScheduleImportResult> ImportAsync(IFormFile file);
        Task<string?> ExportTeacherCalendarAsync(int userId, string semester);
        Task<string?> ExportRoomCalendarAsync(int roomId, string semester);
    }
}