using Sis_Gest_Sali_Echip_Backend.Models.Enums;

namespace Sis_Gest_Sali_Echip_Backend.Models
{
    public class ExamRequest
    {
        public int ExamRequestId { get; set; }
        public int GroupLeaderUserId { get; set; }
        public int RoomId { get; set; }
        public int? ReservationId { get; set; }
        public int? ReviewedByUserId { get; set; }
        public string Subject { get; set; } = string.Empty;
        public string GroupCode { get; set; } = string.Empty;
        public int StudentCount { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string State { get; set; } = ReservationStatus.Pending;
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; }

        public GroupLeader GroupLeader { get; set; } = null!;
        public Room Room { get; set; } = null!;
        public Reservation? Reservation { get; set; }
        public SecretariatStaff? ReviewedBy { get; set; }
    }
}
