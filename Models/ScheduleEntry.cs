using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sis_Gest_Sali_Echip_Backend.Models
{
    public class ScheduleEntry
    {
        [Key]
        public int ScheduleEntryId { get; set; }
        public int TeacherUserId { get; set; }
        public int RoomId { get; set; }
        public string Subject { get; set; } = string.Empty;
        public string Semester { get; set; } = string.Empty;
        public int WeekDay { get; set; } // 1 = luni ... 7 = duminică
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }

        [ForeignKey(nameof(TeacherUserId))]
        public Teacher Teacher { get; set; } = null!;

        [ForeignKey(nameof(RoomId))]
        public Room Room { get; set; } = null!;
    }
}