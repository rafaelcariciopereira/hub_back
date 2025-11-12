namespace HubEmpresas.Domain.Entities;

public class Categoria
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty; // "Receita" ou "Despesa"
    public string? Descricao { get; set; }
    public string? DreGrupo { get; set; }
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    // Relacionamentos
    public virtual ICollection<Receita> Receitas { get; set; } = new List<Receita>();
    public virtual ICollection<Despesa> Despesas { get; set; } = new List<Despesa>();
}
