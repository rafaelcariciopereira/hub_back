using HubEmpresas.Application.DTOs;
using HubEmpresas.Application.Interfaces;
using HubEmpresas.Domain.Entities;

namespace HubEmpresas.Application.Services;

public class ContaService
{
    private readonly IUnitOfWork _unitOfWork;

    public ContaService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<ContaDto>> GetAllAsync()
    {
        var contas = await _unitOfWork.Contas.GetAllAsync();
        return contas.Select(MapToDto);
    }

    public async Task<ContaDto?> GetByIdAsync(int id)
    {
        var conta = await _unitOfWork.Contas.GetByIdAsync(id);
        return conta == null ? null : MapToDto(conta);
    }

    public async Task<ContaDto> CreateAsync(CreateContaDto createDto)
    {
        var conta = new Conta
        {
            Nome = createDto.Nome,
            Tipo = createDto.Tipo,
            SaldoInicial = createDto.SaldoInicial,
            DataSaldoInicial = createDto.DataSaldoInicial,
            Ativo = createDto.Ativo
        };

        await _unitOfWork.Contas.AddAsync(conta);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(conta);
    }

    public async Task<ContaDto?> UpdateAsync(int id, UpdateContaDto updateDto)
    {
        var conta = await _unitOfWork.Contas.GetByIdAsync(id);
        if (conta == null) return null;

        conta.Nome = updateDto.Nome;
        conta.Tipo = updateDto.Tipo;
        conta.SaldoInicial = updateDto.SaldoInicial;
        conta.DataSaldoInicial = updateDto.DataSaldoInicial;
        conta.Ativo = updateDto.Ativo;

        await _unitOfWork.Contas.UpdateAsync(conta);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(conta);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var conta = await _unitOfWork.Contas.GetByIdAsync(id);
        if (conta == null) return false;

        await _unitOfWork.Contas.DeleteAsync(conta);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    private ContaDto MapToDto(Conta conta)
    {
        return new ContaDto
        {
            Id = conta.Id,
            Nome = conta.Nome,
            Tipo = conta.Tipo,
            SaldoInicial = conta.SaldoInicial,
            DataSaldoInicial = conta.DataSaldoInicial,
            Ativo = conta.Ativo
        };
    }
}
