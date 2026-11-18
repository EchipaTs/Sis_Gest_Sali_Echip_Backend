using Sis_Gest_Sali_Echip_Backend.Models;

namespace Sis_Gest_Sali_Echip_Backend.Repositories.Interface
{
    public interface IReservationRepository
    {
        Task<List<Reservation>> SearchAsync(ReservationQuery query);
        Task<Reservation?> GetByIdAsync(int id);
        Task<bool> HasConflictAsync(int resourceId, DateTime start, DateTime end, int? excludeId = null);
        Task<bool> CreateIfNoConflictAsync(Reservation reservation);
        Task SaveChangesAsync();
    }
}