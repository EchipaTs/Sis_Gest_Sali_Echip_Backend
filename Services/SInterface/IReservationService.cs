using Sis_Gest_Sali_Echip_Backend.Models;

namespace Sis_Gest_Sali_Echip_Backend.Services.SInterface
{
    public interface IReservationService
    {
        Task<List<ReservationResponse>> SearchAsync(ReservationQuery query);
        Task<ReservationResponse?> GetByIdAsync(int id);
        Task<ReservationResponse> CreateDirectAsync(CreateReservationRequest request);
        Task<bool> CancelAsync(int id);
    }
}