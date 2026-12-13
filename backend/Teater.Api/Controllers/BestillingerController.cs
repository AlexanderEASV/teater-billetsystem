using Microsoft.AspNetCore.Mvc;
using Teater.Api.Dtos;
using Teater.Api.Services;

namespace Teater.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BestillingerController : ControllerBase
{
    private readonly BestillingService _service;
    
    public BestillingerController(BestillingService service)
    {
        _service = service;
    }

    [HttpPost]
    public IActionResult Reserver(ReservationDto dto)
    {
        var svar = _service.Reserver(dto);
        return LavSvar(svar);
    }

    [HttpPost("{id}/pladser/{pladsId}")]
    public IActionResult TilfoejPlads(int id, int pladsId)
    {
        var svar = _service.TilfoejPlads(id, pladsId);
        return LavSvar(svar);
    }

    [HttpDelete("{id}/pladser/{pladsId}")]
    public IActionResult FjernPlads(int id, int pladsId)
    {
        bool fjernet = _service.FjernPlads(id, pladsId);

        if (!fjernet)
        {
            return NotFound();
        }

        return Ok();
    }

    private IActionResult LavSvar(ReservationSvarDto svar)
    {
        if (svar.Status == "IkkeFundet") return NotFound(svar);
        if (svar.Status == "Optaget") return Conflict(svar);
        if (svar.Status == "Udloebet") return StatusCode(410, svar);
        return Ok(svar);
    }
}
