using Microsoft.AspNetCore.Mvc;
using StudioManagement.DTOs;
using StudioManagement.Services;

namespace StudioManagement.Controllers;

// Programı listeler; oturum ekleme ve güncelleme isteklerini servise iletir.
[ApiController]
[Route("api/sessions")]
public class SessionsController(SessionService service) : ControllerBase
{
    [HttpGet("getTodaySessions")]
    public ActionResult<IReadOnlyList<TodaySessionDto>> GetToday()
    {
        return Ok(service.GetToday());
    }

    [HttpGet("getSessions")]
    public ActionResult<IReadOnlyList<SessionDto>> GetSessions([FromQuery] DateOnly? date, [FromQuery] int? roomId)
        => Ok(service.GetSessions(date, roomId));

    [HttpGet("getSessionById/{id:int}")]
    public ActionResult<SessionDto> GetById(int id)
    {
        return Ok(service.GetById(id));
    }

    [HttpPost("createSession")]
    public ActionResult<SessionDto> Create(SessionRequest request)
    {
        var session = service.Create(request);
        // 201 yanıtının Location başlığı, yeni oturumun okunabileceği adresi gösterir.
        return CreatedAtAction(nameof(GetById), new { id = session.Id }, session);
    }

    [HttpPut("updateSession/{id:int}")]
    public ActionResult<SessionDto> Update(int id, SessionRequest request)
    {
        return Ok(service.Update(id, request));
    }

    // Oturuma kayıtlı üyeler. Adres: GET /api/sessions/getSessionMembers/{id}
    [HttpGet("getSessionMembers/{id:int}")]
    public ActionResult<IReadOnlyList<LookupDto>> GetMembers(int id)
    {
        return Ok(service.GetMembers(id));
    }

    // Üyeyi oturuma kaydet. Adres: POST /api/sessions/addSessionMember/{id}
    [HttpPost("addSessionMember/{id:int}")]
    public ActionResult<IReadOnlyList<LookupDto>> AddMember(int id, SessionMemberRequest request)
    {
        return Ok(service.AddMember(id, request));
    }

    // Yanlış üye–oturum kaydını kaldır. Adres: DELETE /api/sessions/removeSessionMember/{id}/{memberId}
    [HttpDelete("removeSessionMember/{id:int}/{memberId:int}")]
    public ActionResult<IReadOnlyList<LookupDto>> RemoveMember(int id, int memberId)
    {
        return Ok(service.RemoveMember(id, memberId));
    }

    // Oturum silme. Adres: DELETE /api/sessions/deleteSession/{id}
    [HttpDelete("deleteSession/{id:int}")]
    public ActionResult<SessionDto> Delete(int id)
    {
        return Ok(service.Delete(id));
    }
}
