namespace Sis_Gest_Sali_Echip_Backend.Models
{
    public record CreateUserRequest(
        string Name,
        string InstitutionalEmail,
        string Password,
        string Role,
        string? Department,
        string? Office,
        string? GroupCode);

    public record UpdateUserRequest(
        string Name,
        string InstitutionalEmail,
        string Role,
        string? Department,
        string? Office,
        string? GroupCode);

    public record UserResponse(
        int UserId,
        string Name,
        string InstitutionalEmail,
        string Role,
        string? Department,
        string? Office,
        string? GroupCode);

    public record ChangePasswordRequest(int RequestedByUserId, string NewPassword);
}