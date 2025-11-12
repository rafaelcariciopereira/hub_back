namespace HubEmpresas.Domain.Entities;

public class Despesa
{
    public int Id { get; set; }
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
    public bool Recorrente { get; set; } = false;
    public int? Parcelas { get; set; }
    public string Status { get; set; } = "Pendente"; // "Pendente", "Pago", "Cancelado"
    public string? Observacao { get; set; }
    public int? ProjetoId { get; set; }
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    // Relacionamentos
    public virtual Categoria Categoria { get; set; } = null!;
    public virtual Fornecedor? Fornecedor { get; set; }
    public virtual Conta Conta { get; set; } = null!;
    public virtual Projeto? Projeto { get; set; }
}
