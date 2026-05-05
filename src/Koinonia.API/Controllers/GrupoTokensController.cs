using Koinonia.Application.DTOs.GrupoToken;
using Koinonia.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Koinonia.API.Controllers;

[Authorize]
public class GrupoTokensController : BaseController
{
    private readonly IGrupoTokenService _grupoTokenService;

    public GrupoTokensController(IGrupoTokenService grupoTokenService)
    {
        _grupoTokenService = grupoTokenService;
    }

    /// <summary>Gera um novo token de acesso para o grupo (somente admin).</summary>
    [HttpPost("api/grupos/{grupoId:guid}/tokens")]
    public async Task<IActionResult> GerarToken(Guid grupoId, [FromBody] CriarGrupoTokenRequest request)
    {
        var adminId = ObterPessoaId();
        var token = await _grupoTokenService.GerarTokenAsync(adminId, grupoId, request);
        return StatusCode(201, token);
    }

    /// <summary>Retorna o token ativo do grupo (somente admin).</summary>
    [HttpGet("api/grupos/{grupoId:guid}/tokens/ativo")]
    public async Task<IActionResult> ObterTokenAtivo(Guid grupoId)
    {
        var adminId = ObterPessoaId();
        var token = await _grupoTokenService.ObterTokenAtivoAsync(adminId, grupoId);

        if (token is null)
            return NotFound(new { erro = "Nenhum token ativo encontrado para este grupo." });

        return Ok(token);
    }

    /// <summary>Revoga todos os tokens ativos do grupo (somente admin).</summary>
    [HttpDelete("api/grupos/{grupoId:guid}/tokens")]
    public async Task<IActionResult> RevogarToken(Guid grupoId)
    {
        var adminId = ObterPessoaId();
        await _grupoTokenService.RevogarTokenAsync(adminId, grupoId);
        return NoContent();
    }

    /// <summary>Entra em um grupo usando um código de acesso.</summary>
    [HttpPost("api/grupos/entrar")]
    public async Task<IActionResult> EntrarComCodigo([FromBody] EntrarComCodigoRequest request)
    {
        var pessoaId = ObterPessoaId();
        var resposta = await _grupoTokenService.EntrarComCodigoAsync(pessoaId, request);
        return Ok(resposta);
    }
}
