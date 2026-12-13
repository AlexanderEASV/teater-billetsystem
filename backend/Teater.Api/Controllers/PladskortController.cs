using Microsoft.AspNetCore.Mvc;
using Teater.Api.Services;

namespace Teater.Api.Controllers;

[ApiController]
[Route("api/opforelser")]
public class PladskortController : ControllerBase
{
    private readonly PladskortService _service; 

    public PladskortController(PladskortService service)
    {
        _service = service;
    }

    [HttpGet("{id}/pladser")]
    public IActionResult HentPladskort(int id)
    {
        var pladser = _service.HentPladskort(id);

        if (pladser == null)
        {
            return NotFound();
        }

        return Ok(pladser);
    }
}