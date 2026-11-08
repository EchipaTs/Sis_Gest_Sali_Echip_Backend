using Microsoft.AspNetCore.Http.Features;

namespace Sis_Gest_Sali_Echip_Backend.Models
{
    public class Room
    {
        public int ResourceId { get; set; }
        public int Capacity { get; set; }
        public string Building { get; set; } = string.Empty;

        public Resource Resource { get; set; } = null!;
        public ICollection<RoomFeature> RoomFeatures { get; set; } = new List<RoomFeature>();
        public ICollection<ExamRequest> ExamRequests { get; set; } = new List<ExamRequest>();
    }
}
