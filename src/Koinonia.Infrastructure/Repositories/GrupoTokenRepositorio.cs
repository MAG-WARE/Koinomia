using Koinonia.Domain.Entities;
using Koinonia.Domain.Interfaces;
using Koinonia.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Koinonia.Infrastructure.Repositories;

public class GrupoTokenRepositorio : RepositorioBase<GrupoToken>, IGrupoTokenRepositorio
{
    public GrupoTokenRepositorio(KoinoniaDbContext context) : base(context) { }

    public async Task<GrupoToken?> ObterPorCodigoAsync(string codigo)
        => await _dbSet
            .Include(gt => gt.Grupo)
            .FirstOrDefaultAsync(gt => gt.Codigo == codigo.ToUpperInvariant());

    public async Task<GrupoToken?> ObterTokenAtivoDoGrupoAsync(Guid grupoId)
        => await _dbSet
            .FirstOrDefaultAsync(gt => gt.GrupoID == grupoId && gt.Ativo);

    public async Task DesativarTokensDoGrupoAsync(Guid grupoId)
    {
        var tokens = await _dbSet
            .Where(gt => gt.GrupoID == grupoId && gt.Ativo)
            .ToListAsync();

        foreach (var token in tokens)
            token.Ativo = false;
    }
}
