using Sis_Gest_Sali_Echip_Backend.Models;

namespace Sis_Gest_Sali_Echip_Backend.Repositories.Interface
{
    public interface IRoomRepository
    {
        Task<IEnumerable<Room>> GetAllAsync();
        Task<Room?> GetByIdAsync(int id);
        Task<Room> AddAsync(Room room);
        Task<Room> UpdateAsync(Room room);
        Task DeleteAsync(Room room);
        Task<List<Room>> SearchAsync(RoomSearchQuery query);

        Task<Room?> GetByNameAsync(string name);
    }
}
