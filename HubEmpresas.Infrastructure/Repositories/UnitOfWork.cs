using HubEmpresas.Application.Interfaces;
using HubEmpresas.Domain.Entities;
using HubEmpresas.Infrastructure.Data;

namespace HubEmpresas.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public IRepository<Categoria> Categorias { get; }
    public IRepository<Cliente> Clientes { get; }
    public IRepository<Fornecedor> Fornecedores { get; }
    public IRepository<Conta> Contas { get; }
    public IRepository<Receita> Receitas { get; }
    public IRepository<Despesa> Despesas { get; }
    public IRepository<Projeto> Projetos { get; }
    public IRepository<Usuario> Usuarios { get; }

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        Categorias = new Repository<Categoria>(context);
        Clientes = new Repository<Cliente>(context);
        Fornecedores = new Repository<Fornecedor>(context);
        Contas = new Repository<Conta>(context);
        Receitas = new ReceitaRepository(context);
        Despesas = new DespesaRepository(context);
        Projetos = new ProjetoRepository(context);
        Usuarios = new Repository<Usuario>(context);
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
