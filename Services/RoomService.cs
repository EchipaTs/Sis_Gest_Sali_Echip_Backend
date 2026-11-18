using Sis_Gest_Sali_Echip_Backend.Models;
using Sis_Gest_Sali_Echip_Backend.Repositories.Interface;
using Sis_Gest_Sali_Echip_Backend.Services.SInterface;

namespace Sis_Gest_Sali_Echip_Backend.Services
{
    public class RoomService : IRoomService
    {
        private readonly IRoomRepository _roomRepository;

        public RoomService(IRoomRepository roomRepository)
        {
            _roomRepository = roomRepository;
        }

        public async Task<IEnumerable<Room>> GetAllAsync()
        {
            return await _roomRepository.GetAllAsync();
        }

        public async Task<Room?> GetByIdAsync(int id)
        {
            return await _roomRepository.GetByIdAsync(id);
        }

        public async Task<Room> CreateAsync(Room room)
        {
            ValidateRoom(room);

            if (room.Resource == null || string.IsNullOrWhiteSpace(room.Resource.Name))
                throw new ArgumentException("Numele sălii (Resource.Name) este obligatoriu.");

            room.Resource.IsActive = true;
            return await _roomRepository.AddAsync(room);
        }

        public async Task<Room?> UpdateAsync(Room room)
        {
            ValidateRoom(room);

            var existing = await _roomRepository.GetByIdAsync(room.ResourceId);
            if (existing == null)
                return null;

            existing.Capacity = room.Capacity;
            existing.Building = room.Building;

            return await _roomRepository.UpdateAsync(existing);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _roomRepository.GetByIdAsync(id);
            if (existing == null)
                return false;

            await _roomRepository.DeleteAsync(existing);
            return true;
        }

        private static void ValidateRoom(Room room)
        {
            if (room.Capacity <= 0)
                throw new ArgumentException("Capacitatea trebuie să fie mai mare decât 0.");

            if (string.IsNullOrWhiteSpace(room.Building))
                throw new ArgumentException("Clădirea este obligatorie.");
        }

        public async Task<List<Room>> SearchAsync(RoomSearchQuery query)
        {
            if (query.From.HasValue != query.To.HasValue)
                throw new ArgumentException("Pentru căutarea după interval trebuie completate ambele date: De la și Până la.");

            if (query.From.HasValue && query.To <= query.From)
                throw new ArgumentException("Ora de sfârșit trebuie să fie după ora de început.");

            return await _roomRepository.SearchAsync(query);
        }
    }
}