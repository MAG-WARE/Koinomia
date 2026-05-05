using Koinonia.Domain.Entities;

namespace Koinonia.Domain.Interfaces;

public interface IRefreshTokenRepositorio : IRepositorioBase<RefreshToken>
{
    Task<RefreshToken?> ObterPorTokenAsync(string token);
    Task RevogarTokensDaPessoaAsync(int pessoaId);
}
