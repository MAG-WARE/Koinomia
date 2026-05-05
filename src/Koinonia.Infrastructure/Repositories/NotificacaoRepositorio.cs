using Koinonia.Domain.Entities;
using Koinonia.Domain.Interfaces;
using Koinonia.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Koinonia.Infrastructure.Repositories;

public class NotificacaoRepositorio : RepositorioBase<Notificacao>, INotificacaoRepositorio
{
    public NotificacaoRepositorio(KoinoniaDbContext context) : base(context) { }

    public async Task<IEnumerable<Notificacao>> ObterPorUsuarioAsync(int usuarioId, int pagina, int tamanhoPagina)
        => await _dbSet
            .Where(n => n.UsuarioID == usuarioId)
            .OrderByDescending(n => n.DataCriacao)
            .Skip((pagina - 1) * tamanhoPagina)
            .Take(tamanhoPagina)
            .ToListAsync();

    public async Task<int> ContarTotalAsync(int usuarioId)
        => await _dbSet.CountAsync(n => n.UsuarioID == usuarioId);

    public async Task<int> ContarNaoLidasAsync(int usuarioId)
        => await _dbSet.CountAsync(n => n.UsuarioID == usuarioId && !n.Lida);

    public async Task MarcarComoLidaAsync(int notificacaoId)
    {
        var notificacao = await _dbSet.FindAsync(notificacaoId);
        if (notificacao is not null)
            notificacao.Lida = true;
    }

    public async Task MarcarTodasComoLidasAsync(int usuarioId)
    {
        var naoLidas = await _dbSet
            .Where(n => n.UsuarioID == usuarioId && !n.Lida)
            .ToListAsync();

        foreach (var n in naoLidas)
            n.Lida = true;
    }
}
