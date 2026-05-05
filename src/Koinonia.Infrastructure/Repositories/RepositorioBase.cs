using Koinonia.Domain.Interfaces;
using Koinonia.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Koinonia.Infrastructure.Repositories;

public class RepositorioBase<T> : IRepositorioBase<T> where T : class
{
    protected readonly KoinoniaDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public RepositorioBase(KoinoniaDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public async Task<T?> ObterPorIdAsync(int id) => await _dbSet.FindAsync(id);

    public async Task<IEnumerable<T>> ObterTodosAsync() => await _dbSet.ToListAsync();

    public async Task AdicionarAsync(T entidade) => await _dbSet.AddAsync(entidade);

    public void Atualizar(T entidade) => _dbSet.Update(entidade);

    public void Remover(T entidade) => _dbSet.Remove(entidade);
}
