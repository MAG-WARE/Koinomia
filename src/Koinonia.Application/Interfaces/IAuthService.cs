using Koinonia.Application.DTOs.Auth;

namespace Koinonia.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponse> RegistrarAsync(RegistroRequest request);
    Task<AuthResponse> LoginAsync(LoginRequest request);
    Task<AuthResponse> RefreshAsync(string refreshToken);
    Task LogoutAsync(int pessoaId);
    Task<PerfilResponse> ObterPerfilAsync(int pessoaId);
    Task<PerfilResponse> AtualizarPerfilAsync(int pessoaId, AtualizarPerfilRequest request);
}
