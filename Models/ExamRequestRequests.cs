namespace Sis_Gest_Sali_Echip_Backend.Models
{
    public record CreateExamRequestRequest(
        int GroupLeaderUserId,
        int RoomId,
        string Subject,
        string GroupCode,
        int StudentCount,
        DateTime StartTime,
        DateTime EndTime);

    public record ReviewExamRequestRequest(
        int ReviewedByUserId,
        bool Approve,
        string? Comment);

    public record ExamRequestResponse(
        int ExamRequestId,
        int GroupLeaderUserId,
        int RoomId,
        int? ReservationId,
        int? ReviewedByUserId,
        string Subject,
        string GroupCode,
        int StudentCount,
        DateTime StartTime,
        DateTime EndTime,
        string State,
        string? Comment,
        DateTime CreatedAt);
}