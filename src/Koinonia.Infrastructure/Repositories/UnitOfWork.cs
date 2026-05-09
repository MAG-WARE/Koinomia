using Koinonia.Domain.Interfaces;
using Koinonia.Infrastructure.Data;

namespace Koinonia.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly KoinoniaDbContext _context;

    public IPessoaRepositorio Pessoas { get; }
    public IGrupoRepositorio Grupos { get; }
    public IRefreshTokenRepositorio RefreshTokens { get; }
    public IGrupoPessoaRepositorio GrupoPessoas { get; }
    public IConviteRepositorio Convites { get; }
    public IGrupoTokenRepositorio GrupoTokens { get; }
    public INotificacaoRepositorio Notificacoes { get; }
    public IAnotacaoRepositorio Anotacoes { get; }
    public IAnotacaoReacaoRepositorio AnotacaoReacoes { get; }

    public UnitOfWork(KoinoniaDbContext context)
    {
        _context = context;
        Pessoas = new PessoaRepositorio(context);
        Grupos = new GrupoRepositorio(context);
        RefreshTokens = new RefreshTokenRepositorio(context);
        GrupoPessoas = new GrupoPessoaRepositorio(context);
        Convites = new ConviteRepositorio(context);
        GrupoTokens = new GrupoTokenRepositorio(context);
        Notificacoes = new NotificacaoRepositorio(context);
        Anotacoes = new AnotacaoRepositorio(context);
        AnotacaoReacoes = new AnotacaoReacaoRepositorio(context);
    }

    public async Task<int> CommitAsync() => await _context.SaveChangesAsync();
}
