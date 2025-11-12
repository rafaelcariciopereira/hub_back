using HubEmpresas.Application.DTOs;
using HubEmpresas.Application.Interfaces;
using HubEmpresas.Domain.Entities;

namespace HubEmpresas.Application.Services;

public class ReceitaService
{
    private readonly IUnitOfWork _unitOfWork;

    public ReceitaService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<ReceitaDto>> GetAllAsync()
    {
        var receitas = await _unitOfWork.Receitas.GetAllAsync();
        return receitas.Select(MapToDto);
    }

    public async Task<IEnumerable<ReceitaDto>> GetPagedAsync(int page, int pageSize)
    {
        var receitas = await _unitOfWork.Receitas.GetPagedAsync(page, pageSize);
        return receitas.Select(MapToDto);
    }

    public async Task<ReceitaDto?> GetByIdAsync(int id)
    {
        var receita = await _unitOfWork.Receitas.GetByIdAsync(id);
        return receita == null ? null : MapToDto(receita);
    }

    public async Task<ReceitaDto> CreateAsync(CreateReceitaDto createDto)
    {
        var receita = new Receita
        {
            Data = createDto.Data,
            Competencia = createDto.Competencia,
            Descricao = createDto.Descricao,
            CategoriaId = createDto.CategoriaId,
            ClienteId = createDto.ClienteId,
            MeioRecebimento = createDto.MeioRecebimento,
            ContaId = createDto.ContaId,
            ValorBruto = createDto.ValorBruto,
            ImpostosRetidos = createDto.ImpostosRetidos,
            Taxas = createDto.Taxas,
            ValorLiquido = createDto.ValorLiquido,
            Status = createDto.Status,
            Observacao = createDto.Observacao,
            ProjetoId = createDto.ProjetoId
        };

        await _unitOfWork.Receitas.AddAsync(receita);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(await _unitOfWork.Receitas.GetByIdAsync(receita.Id) ?? receita);
    }

    public async Task<ReceitaDto?> UpdateAsync(int id, UpdateReceitaDto updateDto)
    {
        var receita = await _unitOfWork.Receitas.GetByIdAsync(id);
        if (receita == null) return null;

        receita.Data = updateDto.Data;
        receita.Competencia = updateDto.Competencia;
        receita.Descricao = updateDto.Descricao;
        receita.CategoriaId = updateDto.CategoriaId;
        receita.ClienteId = updateDto.ClienteId;
        receita.MeioRecebimento = updateDto.MeioRecebimento;
        receita.ContaId = updateDto.ContaId;
        receita.ValorBruto = updateDto.ValorBruto;
        receita.ImpostosRetidos = updateDto.ImpostosRetidos;
        receita.Taxas = updateDto.Taxas;
        receita.ValorLiquido = updateDto.ValorLiquido;
        receita.Status = updateDto.Status;
        receita.Observacao = updateDto.Observacao;
        receita.ProjetoId = updateDto.ProjetoId;

        await _unitOfWork.Receitas.UpdateAsync(receita);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(await _unitOfWork.Receitas.GetByIdAsync(id) ?? receita);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var receita = await _unitOfWork.Receitas.GetByIdAsync(id);
        if (receita == null) return false;

        await _unitOfWork.Receitas.DeleteAsync(receita);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    private ReceitaDto MapToDto(Receita receita)
    {
        return new ReceitaDto
        {
            Id = receita.Id,
            Data = receita.Data,
            Competencia = receita.Competencia,
            Descricao = receita.Descricao,
            CategoriaId = receita.CategoriaId,
            CategoriaNome = receita.Categoria?.Nome,
            ClienteId = receita.ClienteId,
            ClienteNome = receita.Cliente?.Nome,
            MeioRecebimento = receita.MeioRecebimento,
            ContaId = receita.ContaId,
            ContaNome = receita.Conta?.Nome,
            ValorBruto = receita.ValorBruto,
            ImpostosRetidos = receita.ImpostosRetidos,
            Taxas = receita.Taxas,
            ValorLiquido = receita.ValorLiquido,
            Status = receita.Status,
            Observacao = receita.Observacao,
            ProjetoId = receita.ProjetoId,
            ProjetoNome = receita.Projeto?.Nome
        };
    }
}
