using Koinonia.Application.DTOs.GrupoToken;

namespace Koinonia.Application.Interfaces;

public interface IGrupoTokenService
{
    Task<GrupoTokenResponse> GerarTokenAsync(int adminId, Guid grupoId, CriarGrupoTokenRequest request);
    Task<GrupoTokenResponse?> ObterTokenAtivoAsync(int adminId, Guid grupoId);
    Task RevogarTokenAsync(int adminId, Guid grupoId);
    Task<EntrarComCodigoResponse> EntrarComCodigoAsync(int pessoaId, EntrarComCodigoRequest request);
}
