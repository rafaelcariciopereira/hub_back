using HubEmpresas.Application.DTOs;
using HubEmpresas.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HubEmpresas.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProjetosController : ControllerBase
{
    private readonly ProjetoService _service;

    public ProjetosController(ProjetoService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProjetoDto>>> GetAll()
    {
        var projetos = await _service.GetAllAsync();
        return Ok(projetos);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProjetoDto>> GetById(int id)
    {
        var projeto = await _service.GetByIdAsync(id);
        if (projeto == null)
            return NotFound(new { message = "Projeto não encontrado" });

        return Ok(projeto);
    }

    [HttpPost]
    public async Task<ActionResult<ProjetoDto>> Create([FromBody] CreateProjetoDto createDto)
    {
        try
        {
            var projeto = await _service.CreateAsync(createDto);
            return CreatedAtAction(nameof(GetById), new { id = projeto.Id }, projeto);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ProjetoDto>> Update(int id, [FromBody] UpdateProjetoDto updateDto)
    {
        try
        {
            var projeto = await _service.UpdateAsync(id, updateDto);
            if (projeto == null)
                return NotFound(new { message = "Projeto não encontrado" });

            return Ok(projeto);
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
                return NotFound(new { message = "Projeto não encontrado" });

            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
