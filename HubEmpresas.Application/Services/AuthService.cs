using HubEmpresas.Application.DTOs;
using HubEmpresas.Application.Interfaces;
using HubEmpresas.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace HubEmpresas.Application.Services;

public class AuthService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IConfiguration _configuration;

    public AuthService(IUnitOfWork unitOfWork, IConfiguration configuration)
    {
        _unitOfWork = unitOfWork;
        _configuration = configuration;
    }

    public async Task<LoginResponseDto?> LoginAsync(LoginDto loginDto)
    {
        var usuarios = await _unitOfWork.Usuarios.FindAsync(u => u.Email == loginDto.Email);
        var usuario = usuarios.FirstOrDefault();

        if (usuario == null || !VerifyPassword(loginDto.Senha, usuario.SenhaHash))
            return null;

        var token = GenerateJwtToken(usuario);

        return new LoginResponseDto
        {
            Token = token,
            Usuario = new UsuarioDto
            {
                Id = usuario.Id,
                Nome = usuario.Nome,
                Email = usuario.Email,
                Papel = usuario.Papel
            }
        };
    }

    public async Task<UsuarioDto> RegisterAsync(CreateUsuarioDto createDto)
    {
        var existentes = await _unitOfWork.Usuarios.FindAsync(u => u.Email == createDto.Email);
        if (existentes.Any())
            throw new InvalidOperationException("Email já cadastrado");

        var usuario = new Usuario
        {
            Nome = createDto.Nome,
            Email = createDto.Email,
            SenhaHash = HashPassword(createDto.Senha),
            Papel = createDto.Papel
        };

        await _unitOfWork.Usuarios.AddAsync(usuario);
        await _unitOfWork.SaveChangesAsync();

        return new UsuarioDto
        {
            Id = usuario.Id,
            Nome = usuario.Nome,
            Email = usuario.Email,
            Papel = usuario.Papel
        };
    }

    private string GenerateJwtToken(Usuario usuario)
    {
        var jwtKey = _configuration["JwtSettings:SecretKey"] ?? "HubEmpresas_Secret_Key_2025_Very_Secure_Key_Minimum_32_Characters";
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(ClaimTypes.Name, usuario.Nome),
            new Claim(ClaimTypes.Email, usuario.Email),
            new Claim(ClaimTypes.Role, usuario.Papel)
        };

        var token = new JwtSecurityToken(
            issuer: _configuration["JwtSettings:Issuer"] ?? "HubEmpresasAPI",
            audience: _configuration["JwtSettings:Audience"] ?? "HubEmpresasClient",
            claims: claims,
            expires: DateTime.UtcNow.AddDays(7),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(hashedBytes);
    }

    private bool VerifyPassword(string password, string hash)
    {
        var hashOfInput = HashPassword(password);
        return hashOfInput == hash;
    }
}
