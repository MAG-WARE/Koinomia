namespace Koinonia.Application.DTOs.Notification;

public record NotificacaoResponse(
    int NotificacaoID,
    string Tipo,
    string Titulo,
    string? Mensagem,
    string? ReferenciaID,
    string? ReferenciaTipo,
    bool Lida,
    DateTime DataCriacao);
