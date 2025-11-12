using HubEmpresas.Domain.Entities;

namespace HubEmpresas.Application.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IRepository<Categoria> Categorias { get; }
    IRepository<Cliente> Clientes { get; }
    IRepository<Fornecedor> Fornecedores { get; }
    IRepository<Conta> Contas { get; }
    IRepository<Receita> Receitas { get; }
    IRepository<Despesa> Despesas { get; }
    IRepository<Projeto> Projetos { get; }
    IRepository<Usuario> Usuarios { get; }

    Task<int> SaveChangesAsync();
}
