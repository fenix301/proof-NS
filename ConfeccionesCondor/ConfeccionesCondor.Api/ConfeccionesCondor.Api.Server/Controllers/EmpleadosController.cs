using ConfeccionesCondor.Application.Interfaces;
using ConfeccionesCondor.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmpleadosController : ControllerBase
{
    private readonly IEmpleadoService _service;
    public EmpleadosController(IEmpleadoService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Empleado>>> GetAll() =>
        Ok(await _service.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Empleado>> Get(int id)
    {
        var emp = await _service.GetByIdAsync(id);
        return emp is null ? NotFound() : Ok(emp);
    }

    [HttpPost]
    public async Task<ActionResult<Empleado>> Create([FromBody] Empleado e)
    {
        var created = await _service.CreateAsync(e);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] Empleado e)
    {
        if (id != e.Id) return BadRequest("ID mismatch");
        await _service.UpdateAsync(e);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}
