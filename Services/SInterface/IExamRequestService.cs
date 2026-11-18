using Sis_Gest_Sali_Echip_Backend.Models;

namespace Sis_Gest_Sali_Echip_Backend.Services.SInterface
{
    public interface IExamRequestService
    {
        Task<List<ExamRequestResponse>> GetAllAsync();
        Task<ExamRequestResponse?> GetByIdAsync(int id);
        Task<ExamRequestResponse> CreateAsync(CreateExamRequestRequest request);
        Task<ExamRequestResponse?> ReviewAsync(int id, ReviewExamRequestRequest review);
    }
}