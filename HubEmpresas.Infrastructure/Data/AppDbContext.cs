using HubEmpresas.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HubEmpresas.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Categoria> Categorias { get; set; }
    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<Fornecedor> Fornecedores { get; set; }
    public DbSet<Conta> Contas { get; set; }
    public DbSet<Receita> Receitas { get; set; }
    public DbSet<Despesa> Despesas { get; set; }
    public DbSet<Projeto> Projetos { get; set; }
    public DbSet<Usuario> Usuarios { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Categoria
        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nome).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Tipo).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Descricao).HasMaxLength(500);
            entity.Property(e => e.DreGrupo).HasMaxLength(200);
        });

        // Cliente
        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nome).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Email).HasMaxLength(200);
            entity.Property(e => e.Telefone).HasMaxLength(50);
            entity.Property(e => e.Cnpj).HasMaxLength(20);
            entity.Property(e => e.Observacao).HasMaxLength(1000);
        });

        // Fornecedor
        modelBuilder.Entity<Fornecedor>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nome).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Email).HasMaxLength(200);
            entity.Property(e => e.Telefone).HasMaxLength(50);
            entity.Property(e => e.Cnpj).HasMaxLength(20);
            entity.Property(e => e.Observacao).HasMaxLength(1000);
        });

        // Conta
        modelBuilder.Entity<Conta>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nome).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Tipo).IsRequired().HasMaxLength(100);
            entity.Property(e => e.SaldoInicial).HasColumnType("decimal(18,2)");
        });

        // Receita
        modelBuilder.Entity<Receita>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Descricao).IsRequired().HasMaxLength(500);
            entity.Property(e => e.MeioRecebimento).HasMaxLength(100);
            entity.Property(e => e.ValorBruto).HasColumnType("decimal(18,2)");
            entity.Property(e => e.ImpostosRetidos).HasColumnType("decimal(18,2)");
            entity.Property(e => e.Taxas).HasColumnType("decimal(18,2)");
            entity.Property(e => e.ValorLiquido).HasColumnType("decimal(18,2)");
            entity.Property(e => e.Status).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Observacao).HasMaxLength(1000);

            entity.HasOne(e => e.Categoria)
                .WithMany(c => c.Receitas)
                .HasForeignKey(e => e.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Cliente)
                .WithMany(c => c.Receitas)
                .HasForeignKey(e => e.ClienteId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.Conta)
                .WithMany(c => c.Receitas)
                .HasForeignKey(e => e.ContaId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Projeto)
                .WithMany(p => p.Receitas)
                .HasForeignKey(e => e.ProjetoId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // Despesa
        modelBuilder.Entity<Despesa>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Descricao).IsRequired().HasMaxLength(500);
            entity.Property(e => e.MeioPagamento).HasMaxLength(100);
            entity.Property(e => e.ValorBruto).HasColumnType("decimal(18,2)");
            entity.Property(e => e.ImpostosInclusos).HasColumnType("decimal(18,2)");
            entity.Property(e => e.ValorLiquido).HasColumnType("decimal(18,2)");
            entity.Property(e => e.Status).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Observacao).HasMaxLength(1000);

            entity.HasOne(e => e.Categoria)
                .WithMany(c => c.Despesas)
                .HasForeignKey(e => e.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Fornecedor)
                .WithMany(f => f.Despesas)
                .HasForeignKey(e => e.FornecedorId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.Conta)
                .WithMany(c => c.Despesas)
                .HasForeignKey(e => e.ContaId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Projeto)
                .WithMany(p => p.Despesas)
                .HasForeignKey(e => e.ProjetoId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // Projeto
        modelBuilder.Entity<Projeto>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nome).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Descricao).HasMaxLength(1000);

            entity.HasOne(e => e.Cliente)
                .WithMany(c => c.Projetos)
                .HasForeignKey(e => e.ClienteId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // Usuario
        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nome).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(200);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.SenhaHash).IsRequired();
            entity.Property(e => e.Papel).IsRequired().HasMaxLength(50);
        });
    }
}
