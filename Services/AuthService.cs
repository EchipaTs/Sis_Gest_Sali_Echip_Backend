using Sis_Gest_Sali_Echip_Backend.Models;
using Sis_Gest_Sali_Echip_Backend.Repositories.Interface;
using Sis_Gest_Sali_Echip_Backend.Services.SInterface;

namespace Sis_Gest_Sali_Echip_Backend.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly ITokenService _tokenService;

        public AuthService(IUserRepository userRepository, ITokenService tokenService)
        {
            _userRepository = userRepository;
            _tokenService = tokenService;
        }

        public async Task<LoginResponse?> LoginAsync(LoginRequest request)
        {
            var email = (request.Email ?? string.Empty).Trim().ToLowerInvariant();
            var user = await _userRepository.GetByEmailAsync(email);

            if (user == null || string.IsNullOrEmpty(request.Password) ||
                !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                return null;

            var response = new UserResponse(
                user.UserId,
                user.Name,
                user.InstitutionalEmail,
                user.Role,
                user.Teacher?.Department,
                user.SecretariatStaff?.Office,
                user.GroupLeader?.GroupCode);

            return new LoginResponse(_tokenService.Create(user), response);
        }
    }
}