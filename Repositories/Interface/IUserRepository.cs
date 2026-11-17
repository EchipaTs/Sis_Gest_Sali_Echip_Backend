using Sis_Gest_Sali_Echip_Backend.Models;

namespace Sis_Gest_Sali_Echip_Backend.Repositories.Interface
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);
        Task<List<User>> GetAllAsync();
        Task<User?> GetByIdAsync(int id);
        Task<bool> EmailExistsAsync(string email, int? exceptUserId = null);
        Task AddAsync(User user);
        Task ReplaceRoleAsync(User user, Teacher? teacher, SecretariatStaff? staff, GroupLeader? leader);
        Task SaveChangesAsync();
        Task DeleteAsync(User user);
    }
}