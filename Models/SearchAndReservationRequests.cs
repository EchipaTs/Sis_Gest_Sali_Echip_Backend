namespace Sis_Gest_Sali_Echip_Backend.Models
{
    // Parametrii de căutare a sălilor
    public class RoomSearchQuery
    {
        public int? MinCapacity { get; set; }
        public string? Building { get; set; }
        public int[]? FeatureIds { get; set; }
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
    }

    // Parametrii de căutare a rezervărilor
    public class ReservationQuery
    {
        public int? RoomId { get; set; }
        public int? UserId { get; set; }
        public string? Status { get; set; }
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
    }

    public record CreateReservationRequest(
        int ResourceId,
        int UserId,
        DateTime StartTime,
        DateTime EndTime,
        string? Reason);

    public record ReservationResponse(
        int ReservationId,
        int ResourceId,
        string RoomName,
        int UserId,
        string UserName,
        DateTime StartTime,
        DateTime EndTime,
        string Type,
        string Status,
        string? Reason);
}