using Microsoft.EntityFrameworkCore;
using Sis_Gest_Sali_Echip_Backend.Data;
using Sis_Gest_Sali_Echip_Backend.Models;
using Sis_Gest_Sali_Echip_Backend.Models.Enums;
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

        public async Task<List<Room>> SearchAsync(RoomSearchQuery q)
        {
            var query = _context.Rooms.Include(r => r.Resource).AsQueryable();

            if (q.MinCapacity.HasValue)
                query = query.Where(r => r.Capacity >= q.MinCapacity.Value);

            if (!string.IsNullOrWhiteSpace(q.Building))
                query = query.Where(r => r.Building == q.Building);

            // Sala trebuie să aibă toate dotările cerute: un Where separat pentru fiecare
            if (q.FeatureIds is { Length: > 0 })
            {
                foreach (var featureId in q.FeatureIds)
                {
                    var id = featureId;
                    query = query.Where(r => r.RoomFeatures.Any(rf => rf.FeatureId == id));
                }
            }

            // Excludem sălile cu o rezervare aprobată care se suprapune cu intervalul cerut
            if (q.From.HasValue && q.To.HasValue)
            {
                var from = q.From.Value;
                var to = q.To.Value;
                query = query.Where(r => !_context.Reservations.Any(res =>
                    res.ResourceId == r.ResourceId &&
                    res.Status == ReservationStatus.Approved &&
                    res.StartTime < to &&
                    res.EndTime > from));
            }

            return await query.OrderBy(r => r.Building).ThenBy(r => r.Capacity).ToListAsync();
        }

        public async Task<Room?> GetByNameAsync(string name)
        {
            return await _context.Rooms
                .Include(r => r.Resource)
                .FirstOrDefaultAsync(r => r.Resource.Name == name);
        }

    }
}
