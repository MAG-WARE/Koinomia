using Koinonia.Domain.Entities;
using Koinonia.Domain.Enums;
using Koinonia.Domain.Interfaces;
using Koinonia.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Koinonia.Infrastructure.Repositories;

public class ConviteRepositorio : RepositorioBase<Convite>, IConviteRepositorio
{
    public ConviteRepositorio(KoinoniaDbContext context) : base(context) { }

    public async Task<Convite?> ObterPorIdComDetalhesAsync(int conviteId)
        => await _dbSet
            .Include(c => c.Grupo)
            .Include(c => c.ConvidadoPor)
            .FirstOrDefaultAsync(c => c.ConviteID == conviteId);

    public async Task<IEnumerable<Convite>> ObterConvitesPendentesDoUsuarioAsync(string email)
        => await _dbSet
            .Include(c => c.Grupo)
            .Include(c => c.ConvidadoPor)
            .Where(c => c.ConvidadoEmail == email && c.Status == StatusConvite.Pendente)
            .OrderByDescending(c => c.DataCriacao)
            .ToListAsync();

    public async Task<IEnumerable<Convite>> ObterConvitesDoGrupoAsync(Guid grupoId)
        => await _dbSet
            .Include(c => c.Grupo)
            .Include(c => c.ConvidadoPor)
            .Where(c => c.GrupoID == grupoId)
            .OrderByDescending(c => c.DataCriacao)
            .ToListAsync();

    public async Task<bool> ConvitePendenteExisteAsync(Guid grupoId, string email)
        => await _dbSet.AnyAsync(c =>
            c.GrupoID == grupoId &&
            c.ConvidadoEmail == email &&
            c.Status == StatusConvite.Pendente);
}
