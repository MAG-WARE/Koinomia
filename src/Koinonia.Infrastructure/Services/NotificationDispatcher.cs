using Koinonia.Application.Interfaces;
using Koinonia.Domain.Entities;
using Koinonia.Domain.Interfaces;

namespace Koinonia.Infrastructure.Services;

public class NotificationDispatcher : INotificationDispatcher
{
    private readonly IUnitOfWork _uow;

    public NotificationDispatcher(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task NotificarAsync(int usuarioId, string tipo, string titulo, string mensagem,
        string? referenciaId = null, string? referenciaTipo = null)
    {
        var notificacao = new Notificacao
        {
            UsuarioID = usuarioId,
            Tipo = tipo,
            Titulo = titulo,
            Mensagem = mensagem,
            ReferenciaID = referenciaId,
            ReferenciaTipo = referenciaTipo,
            Lida = false,
            DataCriacao = DateTime.UtcNow
        };

        await _uow.Notificacoes.AdicionarAsync(notificacao);
        await _uow.CommitAsync();
    }

    public async Task NotificarGrupoAsync(Guid grupoId, int excetoUsuarioId, string tipo,
        string titulo, string mensagem, string? referenciaId = null, string? referenciaTipo = null)
    {
        var membros = await _uow.GrupoPessoas.ObterMembrosPorGrupoAsync(grupoId);
        var destinatarios = membros.Where(m => m.PessoaID != excetoUsuarioId).ToList();

        if (!destinatarios.Any()) return;

        var notificacoes = destinatarios.Select(m => new Notificacao
        {
            UsuarioID = m.PessoaID,
            Tipo = tipo,
            Titulo = titulo,
            Mensagem = mensagem,
            ReferenciaID = referenciaId,
            ReferenciaTipo = referenciaTipo,
            Lida = false,
            DataCriacao = DateTime.UtcNow
        }).ToList();

        foreach (var n in notificacoes)
            await _uow.Notificacoes.AdicionarAsync(n);

        await _uow.CommitAsync();
    }
}
