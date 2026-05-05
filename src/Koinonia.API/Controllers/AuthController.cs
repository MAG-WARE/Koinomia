using Koinonia.Application.DTOs.Auth;
using Koinonia.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Koinonia.API.Controllers;

[Route("api/auth")]
public class AuthController : BaseController
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>Registra um novo usuário.</summary>
    [AllowAnonymous]
    [HttpPost("registro")]
    public async Task<IActionResult> Registrar([FromBody] RegistroRequest request)
    {
        var response = await _authService.RegistrarAsync(request);
        return Ok(response);
    }

    /// <summary>Autentica um usuário e retorna os tokens.</summary>
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var response = await _authService.LoginAsync(request);
        return Ok(response);
    }

    /// <summary>Renova o access token usando o refresh token (rotação).</summary>
    [AllowAnonymous]
    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequest request)
    {
        var response = await _authService.RefreshAsync(request.RefreshToken);
        return Ok(response);
    }

    /// <summary>Encerra a sessão revogando todos os refresh tokens.</summary>
    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        var pessoaId = ObterPessoaId();
        await _authService.LogoutAsync(pessoaId);
        return NoContent();
    }
}
