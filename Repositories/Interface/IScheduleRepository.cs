using Sis_Gest_Sali_Echip_Backend.Models;

namespace Sis_Gest_Sali_Echip_Backend.Repositories.Interface
{
    public interface IScheduleRepository
    {
        Task<bool> HasOverlapAsync(int roomId, int teacherUserId, string semester, int weekDay, TimeSpan start, TimeSpan end);
        Task AddRangeAsync(IEnumerable<ScheduleEntry> entries);
        Task<List<ScheduleEntry>> GetByTeacherAsync(int userId, string semester);
        Task<List<ScheduleEntry>> GetByRoomAsync(int roomId, string semester);
    }
}