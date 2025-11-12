using HubEmpresas.Application.DTOs;
using HubEmpresas.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HubEmpresas.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReceitasController : ControllerBase
{
    private readonly ReceitaService _service;

    public ReceitasController(ReceitaService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ReceitaDto>>> GetAll([FromQuery] int? page, [FromQuery] int? pageSize)
    {
        if (page.HasValue && pageSize.HasValue)
        {
            var receitas = await _service.GetPagedAsync(page.Value, pageSize.Value);
            return Ok(receitas);
        }

        var todasReceitas = await _service.GetAllAsync();
        return Ok(todasReceitas);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ReceitaDto>> GetById(int id)
    {
        var receita = await _service.GetByIdAsync(id);
        if (receita == null)
            return NotFound(new { message = "Receita não encontrada" });

        return Ok(receita);
    }

    [HttpPost]
    public async Task<ActionResult<ReceitaDto>> Create([FromBody] CreateReceitaDto createDto)
    {
        try
        {
            var receita = await _service.CreateAsync(createDto);
            return CreatedAtAction(nameof(GetById), new { id = receita.Id }, receita);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ReceitaDto>> Update(int id, [FromBody] UpdateReceitaDto updateDto)
    {
        try
        {
            var receita = await _service.UpdateAsync(id, updateDto);
            if (receita == null)
                return NotFound(new { message = "Receita não encontrada" });

            return Ok(receita);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
  //  [Authorize(Roles = "admin")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var success = await _service.DeleteAsync(id);
            if (!success)
                return NotFound(new { message = "Receita não encontrada" });

            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
