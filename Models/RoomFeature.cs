namespace Sis_Gest_Sali_Echip_Backend.Models
{
    public class RoomFeature
    {
        public int RoomId { get; set; }
        public int FeatureId { get; set; }

        public Room Room { get; set; } = null!;
        public Feature Feature { get; set; } = null!;
    }
}
