namespace HubEmpresas.Domain.Entities;

public class Conta
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty; // Ex: "Banco", "Caixa", "Cartão"
    public decimal SaldoInicial { get; set; }
    public DateTime DataSaldoInicial { get; set; }
    public bool Ativo { get; set; } = true;
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    // Relacionamentos
    public virtual ICollection<Receita> Receitas { get; set; } = new List<Receita>();
    public virtual ICollection<Despesa> Despesas { get; set; } = new List<Despesa>();
}
