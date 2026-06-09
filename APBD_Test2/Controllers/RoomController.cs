using APBD_Test2.Services;
using Microsoft.AspNetCore.Mvc;

namespace APBD_Test2.Controllers;

[ApiController]
[Route("api/rooms")]
public class RoomsController : ControllerBase
{
    private readonly IRoomService _service;

    public RoomsController(IRoomService service)
    {
        _service = service;
    }

    [HttpGet("{id}/guests")]
    public async Task<IActionResult> GetRoomGuests(int id)
    {
        var result = await _service.GetRoomHistoryAsync(id);

        if (result == null)
        {
            return NotFound($"Room with id {id} does not exist.");
        }

        return Ok(result);
    }
}