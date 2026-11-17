using Sis_Gest_Sali_Echip_Backend.Models;

namespace Sis_Gest_Sali_Echip_Backend.Services.SInterface
{
    public interface IAuthService
    {
        Task<UserResponse?> LoginAsync(LoginRequest request);
    }
}