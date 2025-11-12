namespace HubEmpresas.Domain.Entities;

public class Cliente
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Telefone { get; set; }
    public string? Cnpj { get; set; }
    public string? Observacao { get; set; }
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    // Relacionamentos
    public virtual ICollection<Receita> Receitas { get; set; } = new List<Receita>();
    public virtual ICollection<Projeto> Projetos { get; set; } = new List<Projeto>();
}
