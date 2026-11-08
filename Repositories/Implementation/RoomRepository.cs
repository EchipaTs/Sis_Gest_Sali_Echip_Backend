using Microsoft.EntityFrameworkCore;
using Sis_Gest_Sali_Echip_Backend.Data;
using Sis_Gest_Sali_Echip_Backend.Models;
using Sis_Gest_Sali_Echip_Backend.Repositories.Interface;

namespace Sis_Gest_Sali_Echip_Backend.Repositories.Implementation
{
    public class RoomRepository : IRoomRepository
    {
        private readonly ApplicationDbContext _context;

        public RoomRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Room>> GetAllAsync()
        {
            return await _context.Rooms
                .Include(r => r.Resource)
                .ToListAsync();
        }

        public async Task<Room?> GetByIdAsync(int id)
        {
            return await _context.Rooms
                .Include(r => r.Resource)
                .FirstOrDefaultAsync(r => r.ResourceId == id);
        }

        public async Task<Room> AddAsync(Room room)
        {
            _context.Rooms.Add(room);
            await _context.SaveChangesAsync();
            return room;
        }

        public async Task<Room> UpdateAsync(Room room)
        {
            // Entitatea a fost încărcată și modificată în service, deci EF o urmărește deja
            await _context.SaveChangesAsync();
            return room;
        }

        public async Task DeleteAsync(Room room)
        {
            // Ștergem atât sala, cât și Resource-ul părinte
            _context.Rooms.Remove(room);
            _context.Resources.Remove(room.Resource);
            await _context.SaveChangesAsync();
        }
    }
}
