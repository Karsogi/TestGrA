using APBD_Test2.Data;
using APBD_Test2.DTOs.Create;
using APBD_Test2.Entities;
using Microsoft.EntityFrameworkCore;

namespace APBD_Test2.Repositories;

public class GuestRepository : IGuestRepository
{
    private readonly HotelDbContext _context;

    public GuestRepository(HotelDbContext context)
    {
        _context = context;
    }

    public async Task<bool> RoomExistsAsync(int roomId)
    {
        return await _context.Rooms
            .AnyAsync(r => r.RoomId == roomId);
    }

    public async Task AddGuestWithReservationAsync(
        CreateGuestRequestDto dto)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        try
        {
            var guest = new Guest
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Phone = dto.Phone
            };

            var reservation = new Reservation
            {
                Guest = guest,
                RoomId = dto.Reservation.RoomId,
                CheckInDate = dto.Reservation.CheckInDate,
                CheckOutDate = dto.Reservation.CheckInDate.AddDays(1),
                Status = "Booked"
            };

            await _context.Reservations.AddAsync(reservation);

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}