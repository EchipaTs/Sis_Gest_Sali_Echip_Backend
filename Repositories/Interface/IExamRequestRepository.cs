using Sis_Gest_Sali_Echip_Backend.Models;

namespace Sis_Gest_Sali_Echip_Backend.Repositories.Interface
{
    public interface IExamRequestRepository
    {
        Task<List<ExamRequest>> GetAllAsync();
        Task<ExamRequest?> GetByIdAsync(int id);
        Task AddAsync(ExamRequest request);
        Task SaveChangesAsync();
        Task<bool> ApproveAsync(ExamRequest request, Reservation reservation);
    }
}