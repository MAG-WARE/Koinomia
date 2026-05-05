namespace Koinonia.Application.DTOs.Auth;

public record AuthResponse(int PessoaID, string Nome, string Email, string AccessToken, string RefreshToken);
