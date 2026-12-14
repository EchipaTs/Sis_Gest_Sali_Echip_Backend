namespace Sis_Gest_Sali_Echip_Backend.Models
{
    public record LoginRequest(string Email, string Password);

    public record LoginResponse(string Token, UserResponse User);
}