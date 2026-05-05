using Koinonia.Application.DTOs.Convite;

namespace Koinonia.Application.Interfaces;

public interface IConviteService
{
    Task<ConviteResponse> ConvidarAsync(int adminId, Guid grupoId, CriarConviteRequest request);
    Task<IEnumerable<ConviteResponse>> ListarMeusConvitesAsync(int pessoaId);
    Task<IEnumerable<ConviteResponse>> ListarConvitesDoGrupoAsync(int adminId, Guid grupoId);
    Task<ConviteResponse> ResponderAsync(int pessoaId, int conviteId, ResponderConviteRequest request);
    Task CancelarAsync(int adminId, int conviteId);
}
