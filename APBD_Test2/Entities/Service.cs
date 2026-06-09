namespace APBD_Test2.Entities;

using System.ComponentModel.DataAnnotations;

public class Service
{
    [Key]
    public int ServiceId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = null!;

    [MaxLength(200)]
    public string? Description { get; set; }

    public decimal Price { get; set; }

    public int DurationMinutes { get; set; }

    public ICollection<ReservationService> ReservationServices { get; set; }
        = new List<ReservationService>();
}