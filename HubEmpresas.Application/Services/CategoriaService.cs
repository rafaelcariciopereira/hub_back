using HubEmpresas.Application.DTOs;
using HubEmpresas.Application.Interfaces;
using HubEmpresas.Domain.Entities;

namespace HubEmpresas.Application.Services;

public class CategoriaService
{
    private readonly IUnitOfWork _unitOfWork;

    public CategoriaService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<CategoriaDto>> GetAllAsync()
    {
        var categorias = await _unitOfWork.Categorias.GetAllAsync();
        return categorias.Select(MapToDto);
    }

    public async Task<CategoriaDto?> GetByIdAsync(int id)
    {
        var categoria = await _unitOfWork.Categorias.GetByIdAsync(id);
        return categoria == null ? null : MapToDto(categoria);
    }

    public async Task<CategoriaDto> CreateAsync(CreateCategoriaDto createDto)
    {
        var categoria = new Categoria
        {
            Nome = createDto.Nome,
            Tipo = createDto.Tipo,
            Descricao = createDto.Descricao,
            DreGrupo = createDto.DreGrupo
        };

        await _unitOfWork.Categorias.AddAsync(categoria);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(categoria);
    }

    public async Task<CategoriaDto?> UpdateAsync(int id, UpdateCategoriaDto updateDto)
    {
        var categoria = await _unitOfWork.Categorias.GetByIdAsync(id);
        if (categoria == null) return null;

        categoria.Nome = updateDto.Nome;
        categoria.Tipo = updateDto.Tipo;
        categoria.Descricao = updateDto.Descricao;
        categoria.DreGrupo = updateDto.DreGrupo;

        await _unitOfWork.Categorias.UpdateAsync(categoria);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(categoria);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var categoria = await _unitOfWork.Categorias.GetByIdAsync(id);
        if (categoria == null) return false;

        await _unitOfWork.Categorias.DeleteAsync(categoria);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    private CategoriaDto MapToDto(Categoria categoria)
    {
        return new CategoriaDto
        {
            Id = categoria.Id,
            Nome = categoria.Nome,
            Tipo = categoria.Tipo,
            Descricao = categoria.Descricao,
            DreGrupo = categoria.DreGrupo
        };
    }
}
