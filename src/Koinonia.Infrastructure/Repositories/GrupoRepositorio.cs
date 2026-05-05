using Koinonia.Domain.Entities;
using Koinonia.Domain.Interfaces;
using Koinonia.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Koinonia.Infrastructure.Repositories;

public class GrupoRepositorio : RepositorioBase<Grupo>, IGrupoRepositorio
{
    public GrupoRepositorio(KoinoniaDbContext context) : base(context) { }

    public async Task<Grupo?> ObterPorIdComMembrosAsync(Guid grupoId)
        => await _dbSet
            .Include(g => g.Membros)
            .ThenInclude(gp => gp.Pessoa)
            .FirstOrDefaultAsync(g => g.GrupoID == grupoId);

    public async Task<IEnumerable<Grupo>> ObterGruposDaPessoaAsync(int pessoaId)
        => await _dbSet
            .Where(g => g.Membros.Any(gp => gp.PessoaID == pessoaId))
            .ToListAsync();
}
