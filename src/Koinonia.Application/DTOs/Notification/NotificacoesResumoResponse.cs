namespace Koinonia.Application.DTOs.Notification;

public record NotificacoesResumoResponse(
    int Total,
    int NaoLidas,
    IEnumerable<NotificacaoResponse> Notificacoes);
