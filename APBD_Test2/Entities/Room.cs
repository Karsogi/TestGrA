namespace APBD_Test2.Entities;

using System.ComponentModel.DataAnnotations;

public class Room
{
    [Key]
    public int RoomId { get; set; }

    [Required]
    [MaxLength(10)]
    public string RoomNumber { get; set; } = null!;

    [Required]
    [MaxLength(50)]
    public string Type { get; set; } = null!;

    public decimal PricePerNight { get; set; }

    public int Floor { get; set; }

    public ICollection<Reservation> Reservations { get; set; }
        = new List<Reservation>();
}