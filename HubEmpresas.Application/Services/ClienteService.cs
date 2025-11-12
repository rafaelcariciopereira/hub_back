using HubEmpresas.Application.DTOs;
using HubEmpresas.Application.Interfaces;
using HubEmpresas.Domain.Entities;

namespace HubEmpresas.Application.Services;

public class ClienteService
{
    private readonly IUnitOfWork _unitOfWork;

    public ClienteService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<ClienteDto>> GetAllAsync()
    {
        var clientes = await _unitOfWork.Clientes.GetAllAsync();
        return clientes.Select(MapToDto);
    }

    public async Task<ClienteDto?> GetByIdAsync(int id)
    {
        var cliente = await _unitOfWork.Clientes.GetByIdAsync(id);
        return cliente == null ? null : MapToDto(cliente);
    }

    public async Task<ClienteDto> CreateAsync(CreateClienteDto createDto)
    {
        var cliente = new Cliente
        {
            Nome = createDto.Nome,
            Email = createDto.Email,
            Telefone = createDto.Telefone,
            Cnpj = createDto.Cnpj,
            Observacao = createDto.Observacao
        };

        await _unitOfWork.Clientes.AddAsync(cliente);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(cliente);
    }

    public async Task<ClienteDto?> UpdateAsync(int id, UpdateClienteDto updateDto)
    {
        var cliente = await _unitOfWork.Clientes.GetByIdAsync(id);
        if (cliente == null) return null;

        cliente.Nome = updateDto.Nome;
        cliente.Email = updateDto.Email;
        cliente.Telefone = updateDto.Telefone;
        cliente.Cnpj = updateDto.Cnpj;
        cliente.Observacao = updateDto.Observacao;

        await _unitOfWork.Clientes.UpdateAsync(cliente);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(cliente);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var cliente = await _unitOfWork.Clientes.GetByIdAsync(id);
        if (cliente == null) return false;

        await _unitOfWork.Clientes.DeleteAsync(cliente);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    private ClienteDto MapToDto(Cliente cliente)
    {
        return new ClienteDto
        {
            Id = cliente.Id,
            Nome = cliente.Nome,
            Email = cliente.Email,
            Telefone = cliente.Telefone,
            Cnpj = cliente.Cnpj,
            Observacao = cliente.Observacao
        };
    }
}
