namespace Koinonia.Application.Interfaces;

public interface INotificationDispatcher
{
    /// <summary>Envia notificação para um usuário específico.</summary>
    Task NotificarAsync(int usuarioId, string tipo, string titulo, string mensagem,
        string? referenciaId = null, string? referenciaTipo = null);

    /// <summary>Envia notificação para todos os membros de um grupo, exceto o remetente.</summary>
    Task NotificarGrupoAsync(Guid grupoId, int excetoUsuarioId, string tipo,
        string titulo, string mensagem, string? referenciaId = null, string? referenciaTipo = null);
}
