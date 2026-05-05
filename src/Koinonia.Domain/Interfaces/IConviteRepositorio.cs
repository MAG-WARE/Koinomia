using Koinonia.Domain.Entities;

namespace Koinonia.Domain.Interfaces;

public interface IConviteRepositorio : IRepositorioBase<Convite>
{
    Task<Convite?> ObterPorIdComDetalhesAsync(int conviteId);
    Task<IEnumerable<Convite>> ObterConvitesPendentesDoUsuarioAsync(string email);
    Task<IEnumerable<Convite>> ObterConvitesDoGrupoAsync(Guid grupoId);
    Task<bool> ConvitePendenteExisteAsync(Guid grupoId, string email);
}
