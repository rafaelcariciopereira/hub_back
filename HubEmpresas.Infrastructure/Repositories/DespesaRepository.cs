using HubEmpresas.Domain.Entities;
using HubEmpresas.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HubEmpresas.Infrastructure.Repositories;

public class DespesaRepository : Repository<Despesa>
{
    public DespesaRepository(AppDbContext context) : base(context) { }

    public override async Task<Despesa?> GetByIdAsync(int id)
    {
        return await _dbSet
            .Include(d => d.Categoria)
            .Include(d => d.Fornecedor)
            .Include(d => d.Conta)
            .Include(d => d.Projeto)
            .FirstOrDefaultAsync(d => d.Id == id);
    }

    public override async Task<IEnumerable<Despesa>> GetAllAsync()
    {
        return await _dbSet
            .Include(d => d.Categoria)
            .Include(d => d.Fornecedor)
            .Include(d => d.Conta)
            .Include(d => d.Projeto)
            .ToListAsync();
    }

    public override async Task<IEnumerable<Despesa>> GetPagedAsync(int page, int pageSize)
    {
        return await _dbSet
            .Include(d => d.Categoria)
            .Include(d => d.Fornecedor)
            .Include(d => d.Conta)
            .Include(d => d.Projeto)
            .OrderByDescending(d => d.Data)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }
}
