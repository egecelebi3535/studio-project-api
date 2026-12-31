using Microsoft.AspNetCore.Mvc;
using StudioManagement.DTOs;
using StudioManagement.Services;

namespace StudioManagement.Controllers;

// Ders türü listeleme, ekleme, güncelleme ve silme isteklerini LessonTypeService'e yönlendirir.
[ApiController]
[Route("api/lesson-types")]
public class LessonTypesController(LessonTypeService service) : ControllerBase
{
    [HttpGet("getLessonTypes")]
    public ActionResult<IReadOnlyList<LookupDto>> GetLessonTypes()
    {
        return Ok(service.GetLessonTypes());
    }

    [HttpPost("createLessonType")]
    public ActionResult<LookupDto> Create(CatalogRequest request)
    {
        return Created("/api/lesson-types/getLessonTypes", service.Create(request));
    }

    [HttpPut("updateLessonType/{id:int}")]
    public ActionResult<LookupDto> Update(int id, CatalogRequest request)
    {
        return Ok(service.Update(id, request));
    }

    [HttpDelete("deleteLessonType/{id:int}")]
    public ActionResult<LookupDto> Delete(int id)
    {
        return Ok(service.Delete(id));
    }
}
