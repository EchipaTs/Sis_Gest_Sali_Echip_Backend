namespace Sis_Gest_Sali_Echip_Backend.Models
{
    public class SecretariatStaff
    {
        public int UserId { get; set; }
        public string Office { get; set; } = string.Empty;

        public User User { get; set; } = null!;
        public ICollection<ExamRequest> ReviewedRequests { get; set; } = new List<ExamRequest>();
    }
}
