namespace Sis_Gest_Sali_Echip_Backend.Models
{
    public class GroupLeader
    {
        public int UserId { get; set; }
        public string GroupCode { get; set; } = string.Empty;

        public User User { get; set; } = null!;
        public ICollection<ExamRequest> ExamRequests { get; set; } = new List<ExamRequest>();
    }
}
