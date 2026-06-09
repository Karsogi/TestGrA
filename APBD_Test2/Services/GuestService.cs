using APBD_Test2.DTOs.Create;
using APBD_Test2.Repositories;

namespace APBD_Test2.Services;

public class GuestService : IGuestService
{
    private readonly IGuestRepository _repository;
    
    public Task AddGuestAsync(CreateGuestRequestDto dto)
    {
        throw new NotImplementedException();
    }
}