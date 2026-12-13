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

    [HttpGet("{id}")]

        public IActionResult HentBestilling(int id)
        {
            var bestilling = _service.HentBestilling(id);

            if (bestilling == null)
            {
                return NotFound();
            }

            return Ok(bestilling);
        }

        [HttpPut("{id}/godkend")]
        public IActionResult Godkend(int id, GodkendDto dto)
        {
            var status = _service.Godkend(id, dto);

            if (status == "IkkeFundet") return NotFound();
            if (status == "Udloebet") return StatusCode(410, status);
            if (status == "IngenPladser") return BadRequest("Der er ingen pladser i bestillingen");
            return Ok(_service.HentBestilling(id));
        }
    
        [HttpPut("{id}/annuller")]
        public IActionResult Annuller(int id)
        {
            var status = _service.Annuller(id);

            if (status == "IkkeFundet") return NotFound();
            if (status == "KanIkkeAnnulleres") return BadRequest("Bestillingen kan ikke annulleres");

            return Ok();
        }
}

