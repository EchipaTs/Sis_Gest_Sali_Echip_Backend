namespace Sis_Gest_Sali_Echip_Backend.Models
{
    public class Equipment
    {
        public int ResourceId { get; set; }
        public string EquipmentType { get; set; } = string.Empty;
        public string SerialNumber { get; set; } = string.Empty;

        public Resource Resource { get; set; } = null!;
    }
}
