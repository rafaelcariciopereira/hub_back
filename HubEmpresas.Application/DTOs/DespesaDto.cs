namespace HubEmpresas.Application.DTOs;

public class DespesaDto
{
    public int Id { get; set; }
    public DateTime Data { get; set; }
    public DateTime Competencia { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public int CategoriaId { get; set; }
    public string? CategoriaNome { get; set; }
    public int? FornecedorId { get; set; }
    public string? FornecedorNome { get; set; }
    public string? MeioPagamento { get; set; }
    public int ContaId { get; set; }
    public string? ContaNome { get; set; }
    public decimal ValorBruto { get; set; }
    public decimal ImpostosInclusos { get; set; }
    public decimal ValorLiquido { get; set; }
    public bool Recorrente { get; set; }
    public int? Parcelas { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Observacao { get; set; }
    public int? ProjetoId { get; set; }
    public string? ProjetoNome { get; set; }
}

public class CreateDespesaDto
{
    public DateTime Data { get; set; }
    public DateTime Competencia { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public int CategoriaId { get; set; }
    public int? FornecedorId { get; set; }
    public string? MeioPagamento { get; set; }
    public int ContaId { get; set; }
    public decimal ValorBruto { get; set; }
    public decimal ImpostosInclusos { get; set; }
    public decimal ValorLiquido { get; set; }
    public bool Recorrente { get; set; }
    public int? Parcelas { get; set; }
    public string Status { get; set; } = "Pendente";
    public string? Observacao { get; set; }
    public int? ProjetoId { get; set; }
}

public class UpdateDespesaDto
{
    public DateTime Data { get; set; }
    public DateTime Competencia { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public int CategoriaId { get; set; }
    public int? FornecedorId { get; set; }
    public string? MeioPagamento { get; set; }
    public int ContaId { get; set; }
    public decimal ValorBruto { get; set; }
    public decimal ImpostosInclusos { get; set; }
    public decimal ValorLiquido { get; set; }
    public bool Recorrente { get; set; }
    public int? Parcelas { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Observacao { get; set; }
    public int? ProjetoId { get; set; }
}
