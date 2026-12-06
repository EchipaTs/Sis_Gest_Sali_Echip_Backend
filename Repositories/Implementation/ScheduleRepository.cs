using Microsoft.EntityFrameworkCore;
using Sis_Gest_Sali_Echip_Backend.Data;
using Sis_Gest_Sali_Echip_Backend.Models;
using Sis_Gest_Sali_Echip_Backend.Repositories.Interface;

namespace Sis_Gest_Sali_Echip_Backend.Repositories.Implementation
{
    public class ScheduleRepository : IScheduleRepository
    {
        private readonly ApplicationDbContext _context;

        public ScheduleRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        private IQueryable<ScheduleEntry> WithDetails() =>
            _context.ScheduleEntries
                .Include(s => s.Room).ThenInclude(r => r.Resource)
                .Include(s => s.Teacher).ThenInclude(t => t.User);

        public async Task<bool> HasOverlapAsync(int roomId, int teacherUserId, string semester, int weekDay, TimeSpan start, TimeSpan end)
        {
            return await _context.ScheduleEntries.AnyAsync(s =>
                s.Semester == semester &&
                s.WeekDay == weekDay &&
                s.StartTime < end &&
                s.EndTime > start &&
                (s.RoomId == roomId || s.TeacherUserId == teacherUserId));
        }

        public async Task AddRangeAsync(IEnumerable<ScheduleEntry> entries)
        {
            _context.ScheduleEntries.AddRange(entries);
            await _context.SaveChangesAsync();
        }

        public async Task<List<ScheduleEntry>> GetByTeacherAsync(int userId, string semester)
        {
            return await WithDetails()
                .Where(s => s.TeacherUserId == userId && s.Semester == semester)
                .OrderBy(s => s.WeekDay).ThenBy(s => s.StartTime)
                .ToListAsync();
        }

        public async Task<List<ScheduleEntry>> GetByRoomAsync(int roomId, string semester)
        {
            return await WithDetails()
                .Where(s => s.RoomId == roomId && s.Semester == semester)
                .OrderBy(s => s.WeekDay).ThenBy(s => s.StartTime)
                .ToListAsync();
        }
    }
}