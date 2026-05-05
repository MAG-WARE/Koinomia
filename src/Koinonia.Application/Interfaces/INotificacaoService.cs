using Koinonia.Application.DTOs.Notification;

namespace Koinonia.Application.Interfaces;

public interface INotificacaoService
{
    Task<NotificacoesResumoResponse> ListarAsync(int usuarioId, int pagina = 1, int tamanhoPagina = 20);
    Task MarcarComoLidaAsync(int usuarioId, int notificacaoId);
    Task MarcarTodasComoLidasAsync(int usuarioId);
    Task DeletarAsync(int usuarioId, int notificacaoId);
}
