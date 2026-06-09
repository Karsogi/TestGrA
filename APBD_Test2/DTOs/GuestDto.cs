using APBD_Test2.Entities;

namespace APBD_Test2.DTOs;


public class GuestDto
{
    public int GuestId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? Phone { get; set; }
}