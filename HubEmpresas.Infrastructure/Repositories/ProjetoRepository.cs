using HubEmpresas.Domain.Entities;
using HubEmpresas.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HubEmpresas.Infrastructure.Repositories;

public class ProjetoRepository : Repository<Projeto>
{
    public ProjetoRepository(AppDbContext context) : base(context) { }

    public override async Task<Projeto?> GetByIdAsync(int id)
    {
        return await _dbSet
            .Include(p => p.Cliente)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public override async Task<IEnumerable<Projeto>> GetAllAsync()
    {
        return await _dbSet
            .Include(p => p.Cliente)
            .ToListAsync();
    }
}
