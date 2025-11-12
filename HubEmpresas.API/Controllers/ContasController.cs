using HubEmpresas.Application.DTOs;
using HubEmpresas.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HubEmpresas.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ContasController : ControllerBase
{
    private readonly ContaService _service;

    public ContasController(ContaService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ContaDto>>> GetAll()
    {
        var contas = await _service.GetAllAsync();
        return Ok(contas);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ContaDto>> GetById(int id)
    {
        var conta = await _service.GetByIdAsync(id);
        if (conta == null)
            return NotFound(new { message = "Conta não encontrada" });

        return Ok(conta);
    }

    [HttpPost]
    public async Task<ActionResult<ContaDto>> Create([FromBody] CreateContaDto createDto)
    {
        try
        {
            var conta = await _service.CreateAsync(createDto);
            return CreatedAtAction(nameof(GetById), new { id = conta.Id }, conta);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ContaDto>> Update(int id, [FromBody] UpdateContaDto updateDto)
    {
        try
        {
            var conta = await _service.UpdateAsync(id, updateDto);
            if (conta == null)
                return NotFound(new { message = "Conta não encontrada" });

            return Ok(conta);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var success = await _service.DeleteAsync(id);
            if (!success)
                return NotFound(new { message = "Conta não encontrada" });

            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
