using Microsoft.AspNetCore.Mvc;
using StudioManagement.DTOs;
using StudioManagement.Services;

namespace StudioManagement.Controllers;

// Eğitmen listeleme, ekleme, ad güncelleme, silme ve saatlik ücret isteklerini karşılar.
[ApiController]
[Route("api/trainers")]
public class TrainersController(TrainerService service) : ControllerBase
{
    [HttpGet("getTrainers")]
    public ActionResult<IReadOnlyList<LookupDto>> GetTrainers()
    {
        return Ok(service.GetTrainers());
    }

    [HttpPost("createTrainer")]
    public ActionResult<LookupDto> Create(TrainerRequest request)
    {
        return Created("/api/trainers/getTrainers", service.Create(request));
    }

    [HttpPut("updateTrainer/{id:int}")]
    public ActionResult<LookupDto> Update(int id, CatalogRequest request)
    {
        return Ok(service.Update(id, request));
    }

    [HttpDelete("deleteTrainer/{id:int}")]
    public ActionResult<LookupDto> Delete(int id)
    {
        return Ok(service.Delete(id));
    }

    [HttpGet("getTrainerFee/{id:int}")]
    public ActionResult<TrainerFeeDto> GetFee(int id)
    {
        return Ok(service.GetTrainerFee(id));
    }

    [HttpPut("updateTrainerFee/{id:int}")]
    public ActionResult<TrainerFeeDto> UpdateFee(int id, TrainerFeeRequest request)
    {
        return Ok(service.UpdateTrainerFee(id, request));
    }
}
