namespace HubEmpresas.Application.DTOs;

public class ProjetoDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public int? ClienteId { get; set; }
    public string? ClienteNome { get; set; }
}

public class CreateProjetoDto
{
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public int? ClienteId { get; set; }
}

public class UpdateProjetoDto
{
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public int? ClienteId { get; set; }
}
