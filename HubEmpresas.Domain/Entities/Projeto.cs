namespace HubEmpresas.Domain.Entities;

public class Projeto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public int? ClienteId { get; set; }
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    // Relacionamentos
    public virtual Cliente? Cliente { get; set; }
    public virtual ICollection<Receita> Receitas { get; set; } = new List<Receita>();
    public virtual ICollection<Despesa> Despesas { get; set; } = new List<Despesa>();
}
