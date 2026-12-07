using Microsoft.EntityFrameworkCore;
using Sis_Gest_Sali_Echip_Backend.Models;
using Sis_Gest_Sali_Echip_Backend.Models.Enums;
using Sis_Gest_Sali_Echip_Backend.Repositories.Interface;
using Sis_Gest_Sali_Echip_Backend.Services.SInterface;

namespace Sis_Gest_Sali_Echip_Backend.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<IEnumerable<UserResponse>> GetAllAsync()
        {
            var users = await _userRepository.GetAllAsync();
            return users.Select(ToResponse);
        }

        public async Task<UserResponse?> GetByIdAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            return user == null ? null : ToResponse(user);
        }

        public async Task<UserResponse> CreateAsync(CreateUserRequest request)
        {
            ValidateName(request.Name);
            ValidateRole(request.Role);

            var email = NormalizeEmail(request.InstitutionalEmail);
            ValidateEmail(email);

            if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 8)
                throw new ArgumentException("Parola trebuie să aibă cel puțin 8 caractere.");

            if (await _userRepository.EmailExistsAsync(email))
                throw new ArgumentException("Există deja un utilizator cu acest email.");

            var user = new User
            {
                Name = request.Name.Trim(),
                InstitutionalEmail = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                Role = request.Role
            };

            SetRoleEntities(user, request.Role, request.Department, request.Office, request.GroupCode);

            await _userRepository.AddAsync(user);
            return ToResponse(user);
        }

        public async Task<UserResponse?> UpdateAsync(int id, UpdateUserRequest request)
        {
            ValidateName(request.Name);
            ValidateRole(request.Role);

            var email = NormalizeEmail(request.InstitutionalEmail);
            ValidateEmail(email);

            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                return null;

            if (await _userRepository.EmailExistsAsync(email, id))
                throw new ArgumentException("Există deja un utilizator cu acest email.");

            user.Name = request.Name.Trim();
            user.InstitutionalEmail = email;

            if (user.Role != request.Role)
            {
                // Schimbare de rol: construim noile entități într-un obiect temporar și le înlocuim
                user.Role = request.Role;

                var temp = new User();
                SetRoleEntities(temp, request.Role, request.Department, request.Office, request.GroupCode);

                await _userRepository.ReplaceRoleAsync(user, temp.Teacher, temp.SecretariatStaff, temp.GroupLeader);
            }
            else
            {
                // Același rol: actualizăm doar detaliile rolului
                UpdateRoleDetails(user, request.Department, request.Office, request.GroupCode);
                await _userRepository.SaveChangesAsync();
            }

            return ToResponse(user);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                return false;

            try
            {
                await _userRepository.DeleteAsync(user);
            }
            catch (DbUpdateException)
            {
                throw new ArgumentException("Utilizatorul are rezervări sau cereri asociate și nu poate fi șters.");
            }

            return true;
        }

        // Creează obiectul de rol potrivit, pentru utilizator nou sau pentru schimbare de rol
        private static void SetRoleEntities(User user, string role, string? department, string? office, string? groupCode)
        {
            switch (role)
            {
                case UserRole.Teacher:
                    user.Teacher = new Teacher
                    {
                        Department = Required(department, "Departamentul este obligatoriu pentru cadrul didactic.")
                    };
                    break;

                case UserRole.Secretariat:
                    user.SecretariatStaff = new SecretariatStaff
                    {
                        Office = Required(office, "Biroul este obligatoriu pentru secretariat.")
                    };
                    break;

                case UserRole.GroupLeader:
                    user.GroupLeader = new GroupLeader
                    {
                        GroupCode = Required(groupCode, "Grupa este obligatorie pentru șeful de grupă.")
                    };
                    break;

                case UserRole.Admin:
                    break;
            }
        }

        // Actualizează detaliile rolului curent, fără să schimbe tipul rolului
        private static void UpdateRoleDetails(User user, string? department, string? office, string? groupCode)
        {
            switch (user.Role)
            {
                case UserRole.Teacher when user.Teacher != null:
                    user.Teacher.Department = Required(department, "Departamentul este obligatoriu pentru cadrul didactic.");
                    break;

                case UserRole.Secretariat when user.SecretariatStaff != null:
                    user.SecretariatStaff.Office = Required(office, "Biroul este obligatoriu pentru secretariat.");
                    break;

                case UserRole.GroupLeader when user.GroupLeader != null:
                    user.GroupLeader.GroupCode = Required(groupCode, "Grupa este obligatorie pentru șeful de grupă.");
                    break;

                case UserRole.Admin:
                     break;
            }
        }

        private static UserResponse ToResponse(User user) =>
            new(user.UserId,
                user.Name,
                user.InstitutionalEmail,
                user.Role,
                user.Teacher?.Department,
                user.SecretariatStaff?.Office,
                user.GroupLeader?.GroupCode);

        private static string Required(string? value, string message)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException(message);

            return value.Trim();
        }

        private static string NormalizeEmail(string? email) =>
            (email ?? string.Empty).Trim().ToLowerInvariant();

        private static void ValidateName(string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Numele este obligatoriu.");
        }

        private static void ValidateEmail(string normalizedEmail)
        {
            // REQ-01 din SRD: doar adrese instituționale
            if (!normalizedEmail.EndsWith("@usv.ro") && !normalizedEmail.EndsWith("@student.usv.ro"))
                throw new ArgumentException("Email-ul trebuie să fie instituțional (@usv.ro sau @student.usv.ro).");
        }

        private static void ValidateRole(string role)
        {
            var valid = new[] { UserRole.Teacher, UserRole.Secretariat, UserRole.GroupLeader, UserRole.Admin };
            if (!valid.Contains(role))
                throw new ArgumentException("Rolul nu este valid.");
        }

        public async Task<bool> ChangePasswordAsync(int id, ChangePasswordRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.NewPassword) || request.NewPassword.Length < 8)
                throw new ArgumentException("Parola trebuie să aibă cel puțin 8 caractere.");

            var requester = await _userRepository.GetByIdAsync(request.RequestedByUserId);
            if (requester == null || requester.Role != UserRole.Admin)
                throw new ArgumentException("Doar administratorul poate schimba parola.");

            var target = await _userRepository.GetByIdAsync(id);
            if (target == null)
                return false;

            // Un admin nu poate schimba parola altui admin, dar își poate schimba propria parolă
            if (target.Role == UserRole.Admin && target.UserId != requester.UserId)
                throw new ArgumentException("Parola unui alt administrator nu poate fi schimbată.");

            target.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
            await _userRepository.SaveChangesAsync();
            return true;
        }
    }
}