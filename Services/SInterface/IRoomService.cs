using Sis_Gest_Sali_Echip_Backend.Models;

namespace Sis_Gest_Sali_Echip_Backend.Services.SInterface
{
    public interface IRoomService
    {
        Task<IEnumerable<Room>> GetAllAsync();
        Task<Room?> GetByIdAsync(int id);
        Task<Room> CreateAsync(Room room);
        Task<Room?> UpdateAsync(Room room);
        Task<bool> DeleteAsync(int id);
        Task<List<Room>> SearchAsync(RoomSearchQuery query);
    }
}
