using ConfeccionesCondor.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LookupsController : ControllerBase
{
    private readonly ILookupService _service;
    public LookupsController(ILookupService service) => _service = service;

    [HttpGet("tipos-documento")]
    public async Task<IActionResult> TiposDocumento() =>
        Ok(await _service.GetTiposDocumentoAsync());

    [HttpGet("areas")]
    public async Task<IActionResult> Areas() =>
        Ok(await _service.GetAreasAsync());
}
