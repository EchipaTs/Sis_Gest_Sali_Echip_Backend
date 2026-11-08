using Microsoft.AspNetCore.Http.Features;

namespace Sis_Gest_Sali_Echip_Backend.Models
{
    public class Feature
    {
        public int FeatureId { get; set; }
        public string Label { get; set; } = string.Empty;

        public ICollection<RoomFeature> RoomFeatures { get; set; } = new List<RoomFeature>();
    }
}
