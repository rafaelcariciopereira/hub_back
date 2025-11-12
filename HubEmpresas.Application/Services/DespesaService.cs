using HubEmpresas.Application.DTOs;
using HubEmpresas.Application.Interfaces;
using HubEmpresas.Domain.Entities;

namespace HubEmpresas.Application.Services;

public class DespesaService
{
    private readonly IUnitOfWork _unitOfWork;

    public DespesaService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<DespesaDto>> GetAllAsync()
    {
        var despesas = await _unitOfWork.Despesas.GetAllAsync();
        return despesas.Select(MapToDto);
    }

    public async Task<IEnumerable<DespesaDto>> GetPagedAsync(int page, int pageSize)
    {
        var despesas = await _unitOfWork.Despesas.GetPagedAsync(page, pageSize);
        return despesas.Select(MapToDto);
    }

    public async Task<DespesaDto?> GetByIdAsync(int id)
    {
        var despesa = await _unitOfWork.Despesas.GetByIdAsync(id);
        return despesa == null ? null : MapToDto(despesa);
    }

    public async Task<DespesaDto> CreateAsync(CreateDespesaDto createDto)
    {
        var despesa = new Despesa
        {
            Data = createDto.Data,
            Competencia = createDto.Competencia,
            Descricao = createDto.Descricao,
            CategoriaId = createDto.CategoriaId,
            FornecedorId = createDto.FornecedorId,
            MeioPagamento = createDto.MeioPagamento,
            ContaId = createDto.ContaId,
            ValorBruto = createDto.ValorBruto,
            ImpostosInclusos = createDto.ImpostosInclusos,
            ValorLiquido = createDto.ValorLiquido,
            Recorrente = createDto.Recorrente,
            Parcelas = createDto.Parcelas,
            Status = createDto.Status,
            Observacao = createDto.Observacao,
            ProjetoId = createDto.ProjetoId
        };

        await _unitOfWork.Despesas.AddAsync(despesa);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(await _unitOfWork.Despesas.GetByIdAsync(despesa.Id) ?? despesa);
    }

    public async Task<DespesaDto?> UpdateAsync(int id, UpdateDespesaDto updateDto)
    {
        var despesa = await _unitOfWork.Despesas.GetByIdAsync(id);
        if (despesa == null) return null;

        despesa.Data = updateDto.Data;
        despesa.Competencia = updateDto.Competencia;
        despesa.Descricao = updateDto.Descricao;
        despesa.CategoriaId = updateDto.CategoriaId;
        despesa.FornecedorId = updateDto.FornecedorId;
        despesa.MeioPagamento = updateDto.MeioPagamento;
        despesa.ContaId = updateDto.ContaId;
        despesa.ValorBruto = updateDto.ValorBruto;
        despesa.ImpostosInclusos = updateDto.ImpostosInclusos;
        despesa.ValorLiquido = updateDto.ValorLiquido;
        despesa.Recorrente = updateDto.Recorrente;
        despesa.Parcelas = updateDto.Parcelas;
        despesa.Status = updateDto.Status;
        despesa.Observacao = updateDto.Observacao;
        despesa.ProjetoId = updateDto.ProjetoId;

        await _unitOfWork.Despesas.UpdateAsync(despesa);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(await _unitOfWork.Despesas.GetByIdAsync(id) ?? despesa);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var despesa = await _unitOfWork.Despesas.GetByIdAsync(id);
        if (despesa == null) return false;

        await _unitOfWork.Despesas.DeleteAsync(despesa);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    private DespesaDto MapToDto(Despesa despesa)
    {
        return new DespesaDto
        {
            Id = despesa.Id,
            Data = despesa.Data,
            Competencia = despesa.Competencia,
            Descricao = despesa.Descricao,
            CategoriaId = despesa.CategoriaId,
            CategoriaNome = despesa.Categoria?.Nome,
            FornecedorId = despesa.FornecedorId,
            FornecedorNome = despesa.Fornecedor?.Nome,
            MeioPagamento = despesa.MeioPagamento,
            ContaId = despesa.ContaId,
            ContaNome = despesa.Conta?.Nome,
            ValorBruto = despesa.ValorBruto,
            ImpostosInclusos = despesa.ImpostosInclusos,
            ValorLiquido = despesa.ValorLiquido,
            Recorrente = despesa.Recorrente,
            Parcelas = despesa.Parcelas,
            Status = despesa.Status,
            Observacao = despesa.Observacao,
            ProjetoId = despesa.ProjetoId,
            ProjetoNome = despesa.Projeto?.Nome
        };
    }
}
