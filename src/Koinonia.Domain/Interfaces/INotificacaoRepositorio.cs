using Koinonia.Domain.Entities;

namespace Koinonia.Domain.Interfaces;

public interface INotificacaoRepositorio : IRepositorioBase<Notificacao>
{
    Task<IEnumerable<Notificacao>> ObterPorUsuarioAsync(int usuarioId, int pagina, int tamanhoPagina);
    Task<int> ContarTotalAsync(int usuarioId);
    Task<int> ContarNaoLidasAsync(int usuarioId);
    Task MarcarComoLidaAsync(int notificacaoId);
    Task MarcarTodasComoLidasAsync(int usuarioId);
}
