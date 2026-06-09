using APBD_Test2.DTOs.Create;

namespace APBD_Test2.Repositories;

public interface IGuestRepository
{
    Task<bool> RoomExistsAsync(int roomId);

    Task AddGuestWithReservationAsync(
        CreateGuestRequestDto dto);
}