using Koinonia.Domain.Entities;

namespace Koinonia.Domain.Interfaces;

public interface IGrupoTokenRepositorio : IRepositorioBase<GrupoToken>
{
    Task<GrupoToken?> ObterPorCodigoAsync(string codigo);
    Task<GrupoToken?> ObterTokenAtivoDoGrupoAsync(Guid grupoId);
    Task DesativarTokensDoGrupoAsync(Guid grupoId);
}
