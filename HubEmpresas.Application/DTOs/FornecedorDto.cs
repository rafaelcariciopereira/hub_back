namespace HubEmpresas.Application.DTOs;

public class FornecedorDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Telefone { get; set; }
    public string? Cnpj { get; set; }
    public string? Observacao { get; set; }
}

public class CreateFornecedorDto
{
    public string Nome { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Telefone { get; set; }
    public string? Cnpj { get; set; }
    public string? Observacao { get; set; }
}

public class UpdateFornecedorDto
{
    public string Nome { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Telefone { get; set; }
    public string? Cnpj { get; set; }
    public string? Observacao { get; set; }
}
