using Microsoft.EntityFrameworkCore;
using Sis_Gest_Sali_Echip_Backend.Data;
using Sis_Gest_Sali_Echip_Backend.Models;
using Sis_Gest_Sali_Echip_Backend.Repositories.Interface;

namespace Sis_Gest_Sali_Echip_Backend.Repositories.Implementation
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Include-urile aduc detaliile rolului, ca sa putem construi raspunsul
        private IQueryable<User> UsersWithRoles() =>
            _context.Users
                .Include(u => u.Teacher)
                .Include(u => u.SecretariatStaff)
                .Include(u => u.GroupLeader);

        public async Task<List<User>> GetAllAsync()
        {
            return await UsersWithRoles().ToListAsync();
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await UsersWithRoles().FirstOrDefaultAsync(u => u.UserId == id);
        }

        public async Task<bool> EmailExistsAsync(string email, int? exceptUserId = null)
        {
            return await _context.Users.AnyAsync(u =>
                u.InstitutionalEmail == email &&
                (exceptUserId == null || u.UserId != exceptUserId));
        }

        public async Task AddAsync(User user)
        {
            // Utilizatorul și rândul din tabelul de rol se salvează într-un singur SaveChanges
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }

        public async Task ReplaceRoleAsync(User user, Teacher? teacher, SecretariatStaff? staff, GroupLeader? leader)
        {
            try
            {
                
                if (user.Teacher != null) _context.Teachers.Remove(user.Teacher);
                if (user.SecretariatStaff != null) _context.SecretariatStaff.Remove(user.SecretariatStaff);
                if (user.GroupLeader != null) _context.GroupLeaders.Remove(user.GroupLeader);
                await _context.SaveChangesAsync();

                user.Teacher = null;
                user.SecretariatStaff = null;
                user.GroupLeader = null;

                
                if (teacher != null)
                {
                    teacher.UserId = user.UserId;
                    _context.Teachers.Add(teacher);
                }
                if (staff != null)
                {
                    staff.UserId = user.UserId;
                    _context.SecretariatStaff.Add(staff);
                }
                if (leader != null)
                {
                    leader.UserId = user.UserId;
                    _context.GroupLeaders.Add(leader);
                }
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                throw new ArgumentException(
                    "Rolul nu poate fi schimbat: utilizatorul are cereri de examen revizuite sau alte înregistrări legate de rolul actual.");
            }
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(User user)
        {
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await UsersWithRoles().FirstOrDefaultAsync(u => u.InstitutionalEmail == email);
        }
    }
}