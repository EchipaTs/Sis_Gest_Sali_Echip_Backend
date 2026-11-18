using Sis_Gest_Sali_Echip_Backend.Models;
using Sis_Gest_Sali_Echip_Backend.Models.Enums;
using Sis_Gest_Sali_Echip_Backend.Repositories.Interface;
using Sis_Gest_Sali_Echip_Backend.Services.SInterface;

namespace Sis_Gest_Sali_Echip_Backend.Services
{
    public class ExamRequestService : IExamRequestService
    {
        private readonly IExamRequestRepository _examRequestRepository;
        private readonly IUserRepository _userRepository;
        private readonly IRoomRepository _roomRepository;
        private readonly IReservationRepository _reservationRepository;

        public ExamRequestService(
            IExamRequestRepository examRequestRepository,
            IUserRepository userRepository,
            IRoomRepository roomRepository,
            IReservationRepository reservationRepository)
        {
            _examRequestRepository = examRequestRepository;
            _userRepository = userRepository;
            _roomRepository = roomRepository;
            _reservationRepository = reservationRepository;
        }

        public async Task<List<ExamRequestResponse>> GetAllAsync()
        {
            var requests = await _examRequestRepository.GetAllAsync();
            return requests.Select(ToResponse).ToList();
        }

        public async Task<ExamRequestResponse?> GetByIdAsync(int id)
        {
            var request = await _examRequestRepository.GetByIdAsync(id);
            return request == null ? null : ToResponse(request);
        }

        public async Task<ExamRequestResponse> CreateAsync(CreateExamRequestRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Subject))
                throw new ArgumentException("Materia este obligatorie.");

            if (string.IsNullOrWhiteSpace(request.GroupCode))
                throw new ArgumentException("Grupa este obligatorie.");

            if (request.StudentCount <= 0)
                throw new ArgumentException("Numărul de studenți trebuie să fie mai mare decât 0.");

            if (request.EndTime <= request.StartTime)
                throw new ArgumentException("Ora de sfârșit trebuie să fie după ora de început.");

            if (request.StartTime < DateTime.Now)
                throw new ArgumentException("Cererea trebuie să fie pentru un interval din viitor.");

            // Doar un utilizator cu rol de șef de grupă poate trimite cereri
            var leader = await _userRepository.GetByIdAsync(request.GroupLeaderUserId);
            if (leader?.GroupLeader == null)
                throw new ArgumentException("Utilizatorul nu este șef de grupă.");

            var room = await _roomRepository.GetByIdAsync(request.RoomId);
            if (room == null)
                throw new ArgumentException("Sala nu există.");

            if (room.Capacity < request.StudentCount)
                throw new ArgumentException("Capacitatea sălii nu este suficientă pentru numărul de studenți.");

            // Verificare orientativă la creare. Decizia reală se ia la aprobare, în tranzacție.
            if (await _reservationRepository.HasConflictAsync(request.RoomId, request.StartTime, request.EndTime))
                throw new ArgumentException("Sala este deja rezervată în acest interval.");

            var entity = new ExamRequest
            {
                GroupLeaderUserId = request.GroupLeaderUserId,
                RoomId = request.RoomId,
                Subject = request.Subject.Trim(),
                GroupCode = request.GroupCode.Trim(),
                StudentCount = request.StudentCount,
                StartTime = request.StartTime,
                EndTime = request.EndTime,
                State = ReservationStatus.Pending,
                CreatedAt = DateTime.Now
            };

            await _examRequestRepository.AddAsync(entity);
            return ToResponse(entity);
        }

        public async Task<ExamRequestResponse?> ReviewAsync(int id, ReviewExamRequestRequest review)
        {
            // Doar secretariatul aprobă sau respinge cererile
            var reviewer = await _userRepository.GetByIdAsync(review.ReviewedByUserId);
            if (reviewer == null || reviewer.Role != UserRole.Secretariat)
                throw new ArgumentException("Doar secretariatul poate aproba sau respinge cererile.");

            var request = await _examRequestRepository.GetByIdAsync(id);
            if (request == null)
                return null;

            if (request.State != ReservationStatus.Pending)
                throw new ArgumentException("Cererea a fost deja procesată.");

            request.ReviewedByUserId = review.ReviewedByUserId;
            request.Comment = review.Comment?.Trim();

            if (review.Approve)
            {
                var reservation = new Reservation
                {
                    ResourceId = request.RoomId,
                    UserId = request.GroupLeaderUserId,
                    StartTime = request.StartTime,
                    EndTime = request.EndTime,
                    Type = ReservationType.Exam,
                    Status = ReservationStatus.Approved,
                    Reason = request.Subject
                };

                // Verificarea finală de conflict și salvarea au loc în tranzacție
                var approved = await _examRequestRepository.ApproveAsync(request, reservation);
                if (!approved)
                    throw new ArgumentException("Intervalul a fost rezervat între timp.");
            }
            else
            {
                request.State = ReservationStatus.Rejected;
                await _examRequestRepository.SaveChangesAsync();
            }

            return ToResponse(request);
        }

        private static ExamRequestResponse ToResponse(ExamRequest e) =>
            new(e.ExamRequestId,
                e.GroupLeaderUserId,
                e.RoomId,
                e.ReservationId,
                e.ReviewedByUserId,
                e.Subject,
                e.GroupCode,
                e.StudentCount,
                e.StartTime,
                e.EndTime,
                e.State,
                e.Comment,
                e.CreatedAt);
    }
}