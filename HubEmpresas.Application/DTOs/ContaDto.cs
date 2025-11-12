namespace HubEmpresas.Application.DTOs;

public class ContaDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public decimal SaldoInicial { get; set; }
    public DateTime DataSaldoInicial { get; set; }
    public bool Ativo { get; set; }
}

public class CreateContaDto
{
    public string Nome { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public decimal SaldoInicial { get; set; }
    public DateTime DataSaldoInicial { get; set; }
    public bool Ativo { get; set; } = true;
}

public class UpdateContaDto
{
    public string Nome { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public decimal SaldoInicial { get; set; }
    public DateTime DataSaldoInicial { get; set; }
    public bool Ativo { get; set; }
}
