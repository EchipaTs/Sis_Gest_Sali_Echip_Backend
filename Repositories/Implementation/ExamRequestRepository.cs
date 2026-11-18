using System.Data;
using Microsoft.EntityFrameworkCore;
using Sis_Gest_Sali_Echip_Backend.Data;
using Sis_Gest_Sali_Echip_Backend.Models;
using Sis_Gest_Sali_Echip_Backend.Models.Enums;
using Sis_Gest_Sali_Echip_Backend.Repositories.Interface;

namespace Sis_Gest_Sali_Echip_Backend.Repositories.Implementation
{
    public class ExamRequestRepository : IExamRequestRepository
    {
        private readonly ApplicationDbContext _context;

        public ExamRequestRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<ExamRequest>> GetAllAsync()
        {
            return await _context.ExamRequests
                .OrderByDescending(e => e.CreatedAt)
                .ToListAsync();
        }

        public async Task<ExamRequest?> GetByIdAsync(int id)
        {
            return await _context.ExamRequests
                .FirstOrDefaultAsync(e => e.ExamRequestId == id);
        }

        public async Task AddAsync(ExamRequest request)
        {
            _context.ExamRequests.Add(request);
            await _context.SaveChangesAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        // Verificarea de conflict și salvarea rezervării și a cererii au loc în aceeași
        // tranzacție serializabilă. Două aprobări simultane pentru același interval nu pot trece.
        public async Task<bool> ApproveAsync(ExamRequest request, Reservation reservation)
        {
            using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

            var overlap = await _context.Reservations.AnyAsync(r =>
                r.ResourceId == reservation.ResourceId &&
                r.Status == ReservationStatus.Approved &&
                r.StartTime < reservation.EndTime &&
                r.EndTime > reservation.StartTime);

            if (overlap)
                return false;

            _context.Reservations.Add(reservation);
            request.Reservation = reservation;
            request.State = ReservationStatus.Approved;

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return true;
        }
    }
}