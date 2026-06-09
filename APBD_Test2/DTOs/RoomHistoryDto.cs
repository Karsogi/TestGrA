namespace APBD_Test2.DTOs;
public class RoomHistoryDto
{
    public int RoomId { get; set; }

    public string RoomNumber { get; set; } = null!;

    public ICollection<ReservationHistoryDto> Reservations { get; set; }
        = new List<ReservationHistoryDto>();
}