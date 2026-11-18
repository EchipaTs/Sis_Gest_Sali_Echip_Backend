using System.Data;
using Microsoft.EntityFrameworkCore;
using Sis_Gest_Sali_Echip_Backend.Data;
using Sis_Gest_Sali_Echip_Backend.Models;
using Sis_Gest_Sali_Echip_Backend.Models.Enums;
using Sis_Gest_Sali_Echip_Backend.Repositories.Interface;

namespace Sis_Gest_Sali_Echip_Backend.Repositories.Implementation
{
    public class ReservationRepository : IReservationRepository
    {
        private readonly ApplicationDbContext _context;

        public ReservationRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        private IQueryable<Reservation> WithDetails() =>
            _context.Reservations
                .Include(r => r.Resource)
                .Include(r => r.User);

        public async Task<List<Reservation>> SearchAsync(ReservationQuery q)
        {
            var query = WithDetails();

            if (q.RoomId.HasValue)
                query = query.Where(r => r.ResourceId == q.RoomId.Value);

            if (q.UserId.HasValue)
                query = query.Where(r => r.UserId == q.UserId.Value);

            if (!string.IsNullOrWhiteSpace(q.Status))
                query = query.Where(r => r.Status == q.Status);

            // Interval care se suprapune cu cel cerut
            if (q.From.HasValue)
                query = query.Where(r => r.EndTime > q.From.Value);

            if (q.To.HasValue)
                query = query.Where(r => r.StartTime < q.To.Value);

            return await query.OrderBy(r => r.StartTime).ToListAsync();
        }

        public async Task<Reservation?> GetByIdAsync(int id)
        {
            return await WithDetails().FirstOrDefaultAsync(r => r.ReservationId == id);
        }

        public async Task<bool> HasConflictAsync(int resourceId, DateTime start, DateTime end, int? excludeId = null)
        {
            return await _context.Reservations.AnyAsync(r =>
                r.ResourceId == resourceId &&
                r.Status == ReservationStatus.Approved &&
                r.StartTime < end &&
                r.EndTime > start &&
                (excludeId == null || r.ReservationId != excludeId));
        }

        // Verificarea și inserarea sunt în aceeași tranzacție serializabilă.
        // Două cereri simultane pentru același interval nu pot trece amândouă.
        public async Task<bool> CreateIfNoConflictAsync(Reservation reservation)
        {
            using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

            if (await HasConflictAsync(reservation.ResourceId, reservation.StartTime, reservation.EndTime))
                return false;

            _context.Reservations.Add(reservation);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return true;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}