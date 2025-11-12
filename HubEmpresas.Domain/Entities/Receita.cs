namespace HubEmpresas.Domain.Entities;

public class Receita
{
    public int Id { get; set; }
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
    public string Status { get; set; } = "Pendente"; // "Pendente", "Recebido", "Cancelado"
    public string? Observacao { get; set; }
    public int? ProjetoId { get; set; }
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    // Relacionamentos
    public virtual Categoria Categoria { get; set; } = null!;
    public virtual Cliente? Cliente { get; set; }
    public virtual Conta Conta { get; set; } = null!;
    public virtual Projeto? Projeto { get; set; }
}
