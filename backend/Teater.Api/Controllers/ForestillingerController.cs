using Microsoft.AspNetCore.Mvc;
using Teater.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Teater.Api.Dtos;

namespace Teater.Api.Controllers;

[ApiController]
[Route("Api/forestillinger")]
public class ForestillingerController : ControllerBase
{
    private readonly ForestillingService _service;

    public ForestillingerController(ForestillingService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult HentAlle()
    {
        var forestillinger = _service.HentAlle();
        return Ok(forestillinger);
    }

    [HttpGet("{id}/opforelser")]
    public IActionResult HentOpforelser(int id)
    {
        var opforelser = _service.HentOpforelser(id);
        return Ok(opforelser);
    }

    [HttpPut("{id}/salg/{aaben}")]
    [Authorize(Roles = "Admin")]
    public IActionResult SaetSalg(int id, bool aaben)
    {
        var fundet = _service.SaetSalg(id, aaben);
        if (!fundet)
        {
            return NotFound();
        }

        return Ok();
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public IActionResult OpretForestilling(OpretForestillingDto dto)
    {
        var id = _service.OpretForestilling(dto);
        return Created($"/api/forestillinger/{id}", new { id });
    }

    [HttpGet("alle")]
    [Authorize(Roles = "Admin")]
    public IActionResult HentAlleTilAdmin()
    {
        return Ok(_service.HentAlleTilAdmin());
    }
}