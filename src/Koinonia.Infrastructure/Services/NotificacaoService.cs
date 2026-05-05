using Koinonia.Application.DTOs.Notification;
using Koinonia.Application.Interfaces;
using Koinonia.Domain.Exceptions;
using Koinonia.Domain.Interfaces;

namespace Koinonia.Infrastructure.Services;

public class NotificacaoService : INotificacaoService
{
    private readonly IUnitOfWork _uow;

    public NotificacaoService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<NotificacoesResumoResponse> ListarAsync(int usuarioId, int pagina = 1, int tamanhoPagina = 20)
    {
        var notificacoes = await _uow.Notificacoes.ObterPorUsuarioAsync(usuarioId, pagina, tamanhoPagina);
        var total = await _uow.Notificacoes.ContarTotalAsync(usuarioId);
        var naoLidas = await _uow.Notificacoes.ContarNaoLidasAsync(usuarioId);

        var response = notificacoes.Select(n => new NotificacaoResponse(
            n.NotificacaoID, n.Tipo, n.Titulo, n.Mensagem,
            n.ReferenciaID, n.ReferenciaTipo, n.Lida, n.DataCriacao));

        return new NotificacoesResumoResponse(total, naoLidas, response);
    }

    public async Task MarcarComoLidaAsync(int usuarioId, int notificacaoId)
    {
        var notificacao = await _uow.Notificacoes.ObterPorIdAsync(notificacaoId)
            ?? throw new NotFoundException("Notificação", notificacaoId);

        if (notificacao.UsuarioID != usuarioId)
            throw new ForbiddenException("Esta notificação não pertence a você.");

        await _uow.Notificacoes.MarcarComoLidaAsync(notificacaoId);
        await _uow.CommitAsync();
    }

    public async Task MarcarTodasComoLidasAsync(int usuarioId)
    {
        await _uow.Notificacoes.MarcarTodasComoLidasAsync(usuarioId);
        await _uow.CommitAsync();
    }

    public async Task DeletarAsync(int usuarioId, int notificacaoId)
    {
        var notificacao = await _uow.Notificacoes.ObterPorIdAsync(notificacaoId)
            ?? throw new NotFoundException("Notificação", notificacaoId);

        if (notificacao.UsuarioID != usuarioId)
            throw new ForbiddenException("Esta notificação não pertence a você.");

        _uow.Notificacoes.Remover(notificacao);
        await _uow.CommitAsync();
    }
}
