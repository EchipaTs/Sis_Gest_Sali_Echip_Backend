using Sis_Gest_Sali_Echip_Backend.Models.Enums;

namespace Sis_Gest_Sali_Echip_Backend.Models
{
    public class Reservation
    {
        public int ReservationId { get; set; }
        public int ResourceId { get; set; }
        public int UserId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string Type { get; set; } = ReservationType.Direct;
        public string Status { get; set; } = ReservationStatus.Pending;
        public string? Reason { get; set; }

        public Resource Resource { get; set; } = null!;
        public User User { get; set; } = null!;
        public ExamRequest? ExamRequest { get; set; }
    }
}
