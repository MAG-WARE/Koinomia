namespace Koinonia.Domain.Interfaces;

public interface IUnitOfWork
{
    IPessoaRepositorio Pessoas { get; }
    IGrupoRepositorio Grupos { get; }
    IRefreshTokenRepositorio RefreshTokens { get; }
    IGrupoPessoaRepositorio GrupoPessoas { get; }
    IConviteRepositorio Convites { get; }
    IGrupoTokenRepositorio GrupoTokens { get; }
    INotificacaoRepositorio Notificacoes { get; }
    IAnotacaoRepositorio Anotacoes { get; }
    IAnotacaoReacaoRepositorio AnotacaoReacoes { get; }
    Task<int> CommitAsync();
}
