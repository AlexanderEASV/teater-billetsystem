using Microsoft.AspNetCore.Mvc;
using Teater.Api.Services; 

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
}
