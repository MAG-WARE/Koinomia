using Koinonia.Application.DTOs.Auth;
using Koinonia.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Koinonia.API.Controllers;

[Route("api/perfil")]
[Authorize]
public class PerfilController : BaseController
{
    private readonly IAuthService _authService;

    public PerfilController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>Retorna os dados do perfil do usuário autenticado.</summary>
    [HttpGet]
    public async Task<IActionResult> ObterPerfil()
    {
        var pessoaId = ObterPessoaId();
        var perfil = await _authService.ObterPerfilAsync(pessoaId);
        return Ok(perfil);
    }

    /// <summary>Atualiza o nome do usuário autenticado.</summary>
    [HttpPut]
    public async Task<IActionResult> AtualizarPerfil([FromBody] AtualizarPerfilRequest request)
    {
        var pessoaId = ObterPessoaId();
        var perfil = await _authService.AtualizarPerfilAsync(pessoaId, request);
        return Ok(perfil);
    }
}
