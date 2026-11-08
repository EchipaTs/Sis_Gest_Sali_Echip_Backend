namespace Sis_Gest_Sali_Echip_Backend.Models
{
    public class Teacher
    {
        public int UserId { get; set; }
        public string Department { get; set; } = string.Empty;

        public User User { get; set; } = null!;
    }
}
