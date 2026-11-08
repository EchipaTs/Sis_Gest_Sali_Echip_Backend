namespace Sis_Gest_Sali_Echip_Backend.Models
{
    public class Resource
    {
        public int ResourceId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;

        public Room? Room { get; set; }
        public Equipment? Equipment { get; set; }
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}
