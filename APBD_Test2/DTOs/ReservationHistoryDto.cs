using APBD_Test2.Entities;

namespace APBD_Test2.DTOs;

public class ReservationHistoryDto
{
    public int ReservationId { get; set; }

    public DateTime CheckInDate { get; set; }

    public DateTime CheckOutDate { get; set; }

    public string Status { get; set; } = null!;

    public GuestDto Guest { get; set; } = null!;

    public ICollection<ServiceDto> Services { get; set; }
        = new List<ServiceDto>();
}