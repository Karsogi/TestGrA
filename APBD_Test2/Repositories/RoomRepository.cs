using APBD_Test2.Data;
using APBD_Test2.Entities;
using Microsoft.EntityFrameworkCore;

namespace APBD_Test2.Repositories;

public class RoomRepository : IRoomRepository
{
    private readonly HotelDbContext _context;

    public RoomRepository(HotelDbContext context)
    {
        _context = context;
    }

    public async Task<Room?> GetRoomWithHistoryAsync(int roomId)
    {
        return await _context.Rooms
            .Include(r => r.Reservations)
            .ThenInclude(r => r.Guest)
            .Include(r => r.Reservations)
            .ThenInclude(r => r.ReservationServices)
            .ThenInclude(rs => rs.Service)
            .FirstOrDefaultAsync(r => r.RoomId == roomId);
    }
}