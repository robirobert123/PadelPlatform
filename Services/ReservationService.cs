using PadelPlatform.Data;
using PadelPlatform.DTOs;
using Microsoft.EntityFrameworkCore;
using PadelPlatform.Models;

namespace PadelPlatform.Services
{
    public class ReservationService
    {
        private readonly AppDbContext _context; 
        private readonly BlockchainService _blockchainService;

        public ReservationService(AppDbContext context, BlockchainService blockchainService)
        {
            _context = context;
            _blockchainService = blockchainService;
        }

        public async Task<ReservationResponseDTO> CreateReservation(int userId, ReservationCreateDTO dto)
        {
            var court = await _context.Courts.FindAsync(dto.CourtId);
            if (court == null)
                throw new Exception("Court not found");

            var conflict = await _context.Reservations.AnyAsync(r =>
                r.CourtId == dto.CourtId &&
                r.Status != "denied" &&
                r.dateTime < dto.dateTime.AddHours(dto.DurationHours) &&
                r.dateTime.AddHours(r.DurationHours) > dto.dateTime);
            if (conflict)
                throw new Exception("Reservation conflicts with an existing reservation");

            var reservation = new Reservation
            {
                UserId = userId,
                CourtId = dto.CourtId,
                dateTime = dto.dateTime,
                DurationHours = dto.DurationHours,
                Status = "pending",
            };

            _context.Reservations.Add(reservation);
            await _context.SaveChangesAsync();

            return await GetReservationDTO(reservation.Id);
        }

        public async Task<List<ReservationResponseDTO>> GetReservationUser(int userId)
        {
            return await _context.Reservations
                .Include(r => r.User)
                .Include(r => r.Court)
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.CreatedAt)
                .Select(r => new ReservationResponseDTO
                {
                    Id = r.Id,
                    NameUser = r.User.Name,
                    NameCourt = r.Court.Name,
                    dateTime = r.dateTime,
                    DurationHours = r.DurationHours,
                    Status = r.Status,
                    BlockchainTxHash = r.BlockchainTxHash,
                    CreatedAt = r.CreatedAt
                })
                .ToListAsync();
        }

        public async Task<List<ReservationResponseDTO>> GetAllReservations()
        {
            return await _context.Reservations
                .Include(r => r.User)
                .Include(r => r.Court)
                .OrderByDescending(r => r.CreatedAt)
                .Select(r => new ReservationResponseDTO
                {
                    Id = r.Id,
                    NameUser = r.User.Name,
                    NameCourt = r.Court.Name,
                    dateTime = r.dateTime,
                    DurationHours = r.DurationHours,
                    Status = r.Status,
                    BlockchainTxHash = r.BlockchainTxHash,
                    CreatedAt = r.CreatedAt
                })
                .ToListAsync();
        }

        public async Task<ReservationResponseDTO> UpdateReservationStatus(int reservationId, string newStatus)
        {
            var reservation = await _context.Reservations
                .Include(r => r.User)
                .Include(r => r.Court)
                .FirstOrDefaultAsync(r => r.Id == reservationId);
            if (reservation == null)
                throw new Exception("Reservation not found");

            if (newStatus == "approved")
            {
                var txHash = await _blockchainService.RegisterReservation(
                    reservation.Id,
                    reservation.User.Name,
                    reservation.Court.Name,
                    reservation.dateTime);

                reservation.BlockchainTxHash = txHash;
            }

            reservation.Status = newStatus;
            _context.Reservations.Update(reservation);


            await _context.SaveChangesAsync();
            return await GetReservationDTO(reservationId);
        }

        private async Task<ReservationResponseDTO?> GetReservationDTO(int id)
        {
            return await _context.Reservations
                .Include(r => r.User)
                .Include(r => r.Court)
                .Where(r => r.Id == id)
                .Select(r => new ReservationResponseDTO
                {
                    Id = r.Id,
                    NameUser = r.User.Name,
                    NameCourt = r.Court.Name,
                    dateTime = r.dateTime,
                    DurationHours = r.DurationHours,
                    Status = r.Status,
                    BlockchainTxHash = r.BlockchainTxHash,
                    CreatedAt = r.CreatedAt
                })
                .FirstOrDefaultAsync();
        }
    }
}
