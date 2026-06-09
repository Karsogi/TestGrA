using APBD_Test2.DTOs;

namespace APBD_Test2.Services;

public interface IRoomService
{
    Task<RoomHistoryDto?> GetRoomHistoryAsync(int roomId);
}