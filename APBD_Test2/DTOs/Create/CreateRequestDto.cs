namespace APBD_Test2.DTOs.Create;

using System.ComponentModel.DataAnnotations;


public class CreateGuestRequestDto
{
    [Required]
    [MaxLength(50)]
    public string FirstName { get; set; } = null!;

    [Required]
    [MaxLength(100)]
    public string LastName { get; set; } = null!;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = null!;

    [Required]
    [MaxLength(9)]
    public string Phone { get; set; } = null!;

    [Required]
    public CreateReservationDto Reservation { get; set; } = null!;
}