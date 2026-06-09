using APBD_Test2.DTOs.Create;

namespace APBD_Test2.Services;

public interface IGuestService
{
    Task AddGuestAsync(CreateGuestRequestDto dto);
} 
