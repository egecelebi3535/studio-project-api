using Microsoft.AspNetCore.Mvc;
using StudioManagement.DTOs;
using StudioManagement.Services;

namespace StudioManagement.Controllers;

// Salon listeleme, ekleme, güncelleme ve silme isteklerini RoomService'e yönlendirir.
[ApiController]
[Route("api/rooms")]
public class RoomsController(RoomService service) : ControllerBase
{
    [HttpGet("getRooms")]
    public ActionResult<IReadOnlyList<LookupDto>> GetRooms()
    {
        return Ok(service.GetRooms());
    }

    [HttpPost("createRoom")]
    public ActionResult<LookupDto> Create(CatalogRequest request)
    {
        return Created("/api/rooms/getRooms", service.Create(request));
    }

    [HttpPut("updateRoom/{id:int}")]
    public ActionResult<LookupDto> Update(int id, CatalogRequest request)
    {
        return Ok(service.Update(id, request));
    }

    // Salona bağlı oturum varsa Service ConflictException fırlatır ve API 409 döner.
    [HttpDelete("deleteRoom/{id:int}")]
    public ActionResult<LookupDto> Delete(int id)
    {
        return Ok(service.Delete(id));
    }
}
