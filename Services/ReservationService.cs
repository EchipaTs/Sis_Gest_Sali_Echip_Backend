using Sis_Gest_Sali_Echip_Backend.Models;
using Sis_Gest_Sali_Echip_Backend.Models.Enums;
using Sis_Gest_Sali_Echip_Backend.Repositories.Interface;
using Sis_Gest_Sali_Echip_Backend.Services.SInterface;

namespace Sis_Gest_Sali_Echip_Backend.Services
{
    public class ReservationService : IReservationService
    {
        private readonly IReservationRepository _reservationRepository;
        private readonly IRoomRepository _roomRepository;
        private readonly IUserRepository _userRepository;

        public ReservationService(
            IReservationRepository reservationRepository,
            IRoomRepository roomRepository,
            IUserRepository userRepository)
        {
            _reservationRepository = reservationRepository;
            _roomRepository = roomRepository;
            _userRepository = userRepository;
        }

        public async Task<List<ReservationResponse>> SearchAsync(ReservationQuery query)
        {
            if (query.From.HasValue && query.To.HasValue && query.To <= query.From)
                throw new ArgumentException("Ora de sfârșit trebuie să fie după ora de început.");

            var reservations = await _reservationRepository.SearchAsync(query);
            return reservations.Select(ToResponse).ToList();
        }

        public async Task<ReservationResponse?> GetByIdAsync(int id)
        {
            var reservation = await _reservationRepository.GetByIdAsync(id);
            return reservation == null ? null : ToResponse(reservation);
        }

        public async Task<ReservationResponse> CreateDirectAsync(CreateReservationRequest request)
        {
            if (request.EndTime <= request.StartTime)
                throw new ArgumentException("Ora de sfârșit trebuie să fie după ora de început.");

            if (request.StartTime < DateTime.Now)
                throw new ArgumentException("Rezervarea trebuie să fie pentru un interval din viitor.");

            var room = await _roomRepository.GetByIdAsync(request.ResourceId);
            if (room == null)
                throw new ArgumentException("Sala nu există.");

            var user = await _userRepository.GetByIdAsync(request.UserId);
            if (user == null)
                throw new ArgumentException("Utilizatorul nu există.");

            // REQ-01 / CRUD: rezervarea directă este permisă doar cadrelor didactice și secretariatului
            if (user.Role != UserRole.Teacher && user.Role != UserRole.Secretariat)
                throw new ArgumentException("Rezervarea directă este permisă doar cadrelor didactice și secretariatului.");

            var reservation = new Reservation
            {
                ResourceId = request.ResourceId,
                UserId = request.UserId,
                StartTime = request.StartTime,
                EndTime = request.EndTime,
                Type = ReservationType.Direct,
                Status = ReservationStatus.Approved,
                Reason = request.Reason?.Trim()
            };

            var created = await _reservationRepository.CreateIfNoConflictAsync(reservation);
            if (!created)
                throw new ArgumentException("Sala este deja rezervată în acest interval.");

            var saved = await _reservationRepository.GetByIdAsync(reservation.ReservationId);
            return ToResponse(saved!);
        }

        public async Task<bool> CancelAsync(int id)
        {
            var reservation = await _reservationRepository.GetByIdAsync(id);
            if (reservation == null)
                return false;

            if (reservation.Status != ReservationStatus.Approved)
                throw new ArgumentException("Doar rezervările aprobate pot fi anulate.");

            reservation.Status = ReservationStatus.Cancelled;
            await _reservationRepository.SaveChangesAsync();
            return true;
        }

        private static ReservationResponse ToResponse(Reservation r) =>
            new(r.ReservationId,
                r.ResourceId,
                r.Resource.Name,
                r.UserId,
                r.User.Name,
                r.StartTime,
                r.EndTime,
                r.Type,
                r.Status,
                r.Reason);
    }
}