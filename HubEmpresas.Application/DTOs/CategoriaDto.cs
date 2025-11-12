namespace HubEmpresas.Application.DTOs;

public class CategoriaDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public string? DreGrupo { get; set; }
}

public class CreateCategoriaDto
{
    public string Nome { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public string? DreGrupo { get; set; }
}

public class UpdateCategoriaDto
{
    public string Nome { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public string? DreGrupo { get; set; }
}
