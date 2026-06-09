using APBD_Test2.Entities;

namespace APBD_Test2.DTOs;

public class ServiceDto
{
    public int ServiceId { get; set; }

    public string Name { get; set; } = null!;

    public decimal Price { get; set; }

    public int Quantity { get; set; }

    public DateTime ServiceDate { get; set; }
}