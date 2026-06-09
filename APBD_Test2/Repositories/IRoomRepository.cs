using APBD_Test2.Entities;

namespace APBD_Test2.Repositories;


public interface IRoomRepository
{
    Task<Room?> GetRoomWithHistoryAsync(int roomId);
}