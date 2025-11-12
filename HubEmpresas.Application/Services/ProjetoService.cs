using HubEmpresas.Application.DTOs;
using HubEmpresas.Application.Interfaces;
using HubEmpresas.Domain.Entities;

namespace HubEmpresas.Application.Services;

public class ProjetoService
{
    private readonly IUnitOfWork _unitOfWork;

    public ProjetoService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<ProjetoDto>> GetAllAsync()
    {
        var projetos = await _unitOfWork.Projetos.GetAllAsync();
        return projetos.Select(MapToDto);
    }

    public async Task<ProjetoDto?> GetByIdAsync(int id)
    {
        var projeto = await _unitOfWork.Projetos.GetByIdAsync(id);
        return projeto == null ? null : MapToDto(projeto);
    }

    public async Task<ProjetoDto> CreateAsync(CreateProjetoDto createDto)
    {
        var projeto = new Projeto
        {
            Nome = createDto.Nome,
            Descricao = createDto.Descricao,
            ClienteId = createDto.ClienteId
        };

        await _unitOfWork.Projetos.AddAsync(projeto);
        await _unitOfWork.SaveChangesAsync();

        var resultado = await _unitOfWork.Projetos.GetByIdAsync(projeto.Id);
        return MapToDto(resultado ?? projeto);
    }

    public async Task<ProjetoDto?> UpdateAsync(int id, UpdateProjetoDto updateDto)
    {
        var projeto = await _unitOfWork.Projetos.GetByIdAsync(id);
        if (projeto == null) return null;

        projeto.Nome = updateDto.Nome;
        projeto.Descricao = updateDto.Descricao;
        projeto.ClienteId = updateDto.ClienteId;

        await _unitOfWork.Projetos.UpdateAsync(projeto);
        await _unitOfWork.SaveChangesAsync();

        var resultado = await _unitOfWork.Projetos.GetByIdAsync(id);
        return MapToDto(resultado ?? projeto);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var projeto = await _unitOfWork.Projetos.GetByIdAsync(id);
        if (projeto == null) return false;

        await _unitOfWork.Projetos.DeleteAsync(projeto);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    private ProjetoDto MapToDto(Projeto projeto)
    {
        return new ProjetoDto
        {
            Id = projeto.Id,
            Nome = projeto.Nome,
            Descricao = projeto.Descricao,
            ClienteId = projeto.ClienteId,
            ClienteNome = projeto.Cliente?.Nome
        };
    }
}
