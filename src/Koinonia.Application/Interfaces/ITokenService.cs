using Koinonia.Domain.Entities;

namespace Koinonia.Application.Interfaces;

public interface ITokenService
{
    string GerarAccessToken(Pessoa pessoa);
    string GerarRefreshToken();
}
