using HubEmpresas.Application.DTOs;
using HubEmpresas.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HubEmpresas.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class FornecedoresController : ControllerBase
{
    private readonly FornecedorService _service;

    public FornecedoresController(FornecedorService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<FornecedorDto>>> GetAll()
    {
        var fornecedores = await _service.GetAllAsync();
        return Ok(fornecedores);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<FornecedorDto>> GetById(int id)
    {
        var fornecedor = await _service.GetByIdAsync(id);
        if (fornecedor == null)
            return NotFound(new { message = "Fornecedor não encontrado" });

        return Ok(fornecedor);
    }

    [HttpPost]
    public async Task<ActionResult<FornecedorDto>> Create([FromBody] CreateFornecedorDto createDto)
    {
        try
        {
            var fornecedor = await _service.CreateAsync(createDto);
            return CreatedAtAction(nameof(GetById), new { id = fornecedor.Id }, fornecedor);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<FornecedorDto>> Update(int id, [FromBody] UpdateFornecedorDto updateDto)
    {
        try
        {
            var fornecedor = await _service.UpdateAsync(id, updateDto);
            if (fornecedor == null)
                return NotFound(new { message = "Fornecedor não encontrado" });

            return Ok(fornecedor);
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
                return NotFound(new { message = "Fornecedor não encontrado" });

            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
