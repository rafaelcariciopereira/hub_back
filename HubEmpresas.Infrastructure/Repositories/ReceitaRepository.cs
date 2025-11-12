using HubEmpresas.Domain.Entities;
using HubEmpresas.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HubEmpresas.Infrastructure.Repositories;

public class ReceitaRepository : Repository<Receita>
{
    public ReceitaRepository(AppDbContext context) : base(context) { }

    public override async Task<Receita?> GetByIdAsync(int id)
    {
        return await _dbSet
            .Include(r => r.Categoria)
            .Include(r => r.Cliente)
            .Include(r => r.Conta)
            .Include(r => r.Projeto)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public override async Task<IEnumerable<Receita>> GetAllAsync()
    {
        return await _dbSet
            .Include(r => r.Categoria)
            .Include(r => r.Cliente)
            .Include(r => r.Conta)
            .Include(r => r.Projeto)
            .ToListAsync();
    }

    public override async Task<IEnumerable<Receita>> GetPagedAsync(int page, int pageSize)
    {
        return await _dbSet
            .Include(r => r.Categoria)
            .Include(r => r.Cliente)
            .Include(r => r.Conta)
            .Include(r => r.Projeto)
            .OrderByDescending(r => r.Data)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }
}
