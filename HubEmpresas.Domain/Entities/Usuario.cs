namespace HubEmpresas.Domain.Entities;

public class Usuario
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string SenhaHash { get; set; } = string.Empty;
    public string Papel { get; set; } = "comum"; // "admin" ou "comum"
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
}
