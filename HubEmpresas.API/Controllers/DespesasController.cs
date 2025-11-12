using HubEmpresas.Application.DTOs;
using HubEmpresas.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HubEmpresas.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DespesasController : ControllerBase
{
    private readonly DespesaService _service;

    public DespesasController(DespesaService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<DespesaDto>>> GetAll([FromQuery] int? page, [FromQuery] int? pageSize)
    {
        if (page.HasValue && pageSize.HasValue)
        {
            var despesas = await _service.GetPagedAsync(page.Value, pageSize.Value);
            return Ok(despesas);
        }

        var todasDespesas = await _service.GetAllAsync();
        return Ok(todasDespesas);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<DespesaDto>> GetById(int id)
    {
        var despesa = await _service.GetByIdAsync(id);
        if (despesa == null)
            return NotFound(new { message = "Despesa não encontrada" });

        return Ok(despesa);
    }

    [HttpPost]
    public async Task<ActionResult<DespesaDto>> Create([FromBody] CreateDespesaDto createDto)
    {
        try
        {
            var despesa = await _service.CreateAsync(createDto);
            return CreatedAtAction(nameof(GetById), new { id = despesa.Id }, despesa);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<DespesaDto>> Update(int id, [FromBody] UpdateDespesaDto updateDto)
    {
        try
        {
            var despesa = await _service.UpdateAsync(id, updateDto);
            if (despesa == null)
                return NotFound(new { message = "Despesa não encontrada" });

            return Ok(despesa);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    //[Authorize(Roles = "admin")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var success = await _service.DeleteAsync(id);
            if (!success)
                return NotFound(new { message = "Despesa não encontrada" });

            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
