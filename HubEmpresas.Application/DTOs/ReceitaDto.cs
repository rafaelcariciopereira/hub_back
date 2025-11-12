namespace HubEmpresas.Application.DTOs;

public class ReceitaDto
{
    public int Id { get; set; }
    public DateTime Data { get; set; }
    public DateTime Competencia { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public int CategoriaId { get; set; }
    public string? CategoriaNome { get; set; }
    public int? ClienteId { get; set; }
    public string? ClienteNome { get; set; }
    public string? MeioRecebimento { get; set; }
    public int ContaId { get; set; }
    public string? ContaNome { get; set; }
    public decimal ValorBruto { get; set; }
    public decimal ImpostosRetidos { get; set; }
    public decimal Taxas { get; set; }
    public decimal ValorLiquido { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Observacao { get; set; }
    public int? ProjetoId { get; set; }
    public string? ProjetoNome { get; set; }
}

public class CreateReceitaDto
{
    public DateTime Data { get; set; }
    public DateTime Competencia { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public int CategoriaId { get; set; }
    public int? ClienteId { get; set; }
    public string? MeioRecebimento { get; set; }
    public int ContaId { get; set; }
    public decimal ValorBruto { get; set; }
    public decimal ImpostosRetidos { get; set; }
    public decimal Taxas { get; set; }
    public decimal ValorLiquido { get; set; }
    public string Status { get; set; } = "Pendente";
    public string? Observacao { get; set; }
    public int? ProjetoId { get; set; }
}

public class UpdateReceitaDto
{
    public DateTime Data { get; set; }
    public DateTime Competencia { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public int CategoriaId { get; set; }
    public int? ClienteId { get; set; }
    public string? MeioRecebimento { get; set; }
    public int ContaId { get; set; }
    public decimal ValorBruto { get; set; }
    public decimal ImpostosRetidos { get; set; }
    public decimal Taxas { get; set; }
    public decimal ValorLiquido { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Observacao { get; set; }
    public int? ProjetoId { get; set; }
}
