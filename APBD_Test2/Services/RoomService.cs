using APBD_Test2.DTOs;
using APBD_Test2.Repositories;

namespace APBD_Test2.Services;


public class RoomService : IRoomService
{
    private readonly IRoomRepository _repository;

    public RoomService(IRoomRepository repository)
    {
        _repository = repository;
    }

    public async Task<RoomHistoryDto?> GetRoomHistoryAsync(int roomId)
    {
        var room =
            await _repository.GetRoomWithHistoryAsync(roomId);

        if (room == null)
        {
            return null;
        }

        return new RoomHistoryDto
        {
            RoomId = room.RoomId,
            RoomNumber = room.RoomNumber,

            Reservations = room.Reservations
                .Select(r => new ReservationHistoryDto
                {
                    ReservationId = r.ReservationId,
                    CheckInDate = r.CheckInDate,
                    CheckOutDate = r.CheckOutDate,
                    Status = r.Status,

                    Guest = new GuestDto
                    {
                        GuestId = r.Guest.GuestId,
                        FirstName = r.Guest.FirstName,
                        LastName = r.Guest.LastName,
                        Email = r.Guest.Email,
                        Phone = r.Guest.Phone
                    },

                    Services = r.ReservationServices
                        .Select(rs => new ServiceDto
                        {
                            ServiceId = rs.ServiceId,
                            Name = rs.Service.Name,
                            Price = rs.Service.Price,
                            Quantity = rs.Quantity,
                            ServiceDate = rs.ServiceDate
                        })
                        .ToList()

                }).ToList()
        };
    }
}