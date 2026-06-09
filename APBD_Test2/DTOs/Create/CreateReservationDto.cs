using System.ComponentModel.DataAnnotations;
using APBD_Test2.Entities;

namespace APBD_Test2.DTOs.Create;

public class CreateReservationDto
{
    [Key]
    public int ReservationId { get; set; }

    public int GuestId { get; set; }

    public int RoomId { get; set; }

    public DateTime CheckInDate { get; set; }

    public DateTime CheckOutDate { get; set; }

    [Required]
    [MaxLength(50)]
    public string Status { get; set; } = null!;

    public Guest Guest { get; set; } = null!;

    public Room Room { get; set; } = null!;

    public ICollection<ReservationService> ReservationServices { get; set; }
        = new List<ReservationService>();
}