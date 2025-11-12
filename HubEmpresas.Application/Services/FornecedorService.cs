using HubEmpresas.Application.DTOs;
using HubEmpresas.Application.Interfaces;
using HubEmpresas.Domain.Entities;

namespace HubEmpresas.Application.Services;

public class FornecedorService
{
    private readonly IUnitOfWork _unitOfWork;

    public FornecedorService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<FornecedorDto>> GetAllAsync()
    {
        var fornecedores = await _unitOfWork.Fornecedores.GetAllAsync();
        return fornecedores.Select(MapToDto);
    }

    public async Task<FornecedorDto?> GetByIdAsync(int id)
    {
        var fornecedor = await _unitOfWork.Fornecedores.GetByIdAsync(id);
        return fornecedor == null ? null : MapToDto(fornecedor);
    }

    public async Task<FornecedorDto> CreateAsync(CreateFornecedorDto createDto)
    {
        var fornecedor = new Fornecedor
        {
            Nome = createDto.Nome,
            Email = createDto.Email,
            Telefone = createDto.Telefone,
            Cnpj = createDto.Cnpj,
            Observacao = createDto.Observacao
        };

        await _unitOfWork.Fornecedores.AddAsync(fornecedor);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(fornecedor);
    }

    public async Task<FornecedorDto?> UpdateAsync(int id, UpdateFornecedorDto updateDto)
    {
        var fornecedor = await _unitOfWork.Fornecedores.GetByIdAsync(id);
        if (fornecedor == null) return null;

        fornecedor.Nome = updateDto.Nome;
        fornecedor.Email = updateDto.Email;
        fornecedor.Telefone = updateDto.Telefone;
        fornecedor.Cnpj = updateDto.Cnpj;
        fornecedor.Observacao = updateDto.Observacao;

        await _unitOfWork.Fornecedores.UpdateAsync(fornecedor);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(fornecedor);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var fornecedor = await _unitOfWork.Fornecedores.GetByIdAsync(id);
        if (fornecedor == null) return false;

        await _unitOfWork.Fornecedores.DeleteAsync(fornecedor);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    private FornecedorDto MapToDto(Fornecedor fornecedor)
    {
        return new FornecedorDto
        {
            Id = fornecedor.Id,
            Nome = fornecedor.Nome,
            Email = fornecedor.Email,
            Telefone = fornecedor.Telefone,
            Cnpj = fornecedor.Cnpj,
            Observacao = fornecedor.Observacao
        };
    }
}
