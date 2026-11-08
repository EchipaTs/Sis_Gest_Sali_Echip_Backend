namespace Sis_Gest_Sali_Echip_Backend.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string InstitutionalEmail { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;

        public Teacher? Teacher { get; set; }
        public SecretariatStaff? SecretariatStaff { get; set; }
        public GroupLeader? GroupLeader { get; set; }

        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    }
}
