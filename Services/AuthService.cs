using Sis_Gest_Sali_Echip_Backend.Models;
using Sis_Gest_Sali_Echip_Backend.Repositories.Interface;
using Sis_Gest_Sali_Echip_Backend.Services.SInterface;

namespace Sis_Gest_Sali_Echip_Backend.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;

        public AuthService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<UserResponse?> LoginAsync(LoginRequest request)
        {
            var email = (request.Email ?? string.Empty).Trim().ToLowerInvariant();
            var user = await _userRepository.GetByEmailAsync(email);

            // Același răspuns pentru email inexistent și parolă greșită
            if (user == null || string.IsNullOrEmpty(request.Password) ||
                !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                return null;

            return new UserResponse(
                user.UserId,
                user.Name,
                user.InstitutionalEmail,
                user.Role,
                user.Teacher?.Department,
                user.SecretariatStaff?.Office,
                user.GroupLeader?.GroupCode);
        }
    }
}