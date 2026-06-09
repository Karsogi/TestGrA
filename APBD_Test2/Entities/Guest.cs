namespace APBD_Test2.Entities;

using System.ComponentModel.DataAnnotations;


public class Guest
{
    [Key]
    public int GuestId { get; set; }

    [Required]
    [MaxLength(50)]
    public string FirstName { get; set; } = null!;

    [Required]
    [MaxLength(100)]
    public string LastName { get; set; } = null!;

    [Required]
    [MaxLength(100)]
    public string Email { get; set; } = null!;

    [MaxLength(9)]
    public string? Phone { get; set; }

    public ICollection<Reservation> Reservations { get; set; }
        = new List<Reservation>();
}