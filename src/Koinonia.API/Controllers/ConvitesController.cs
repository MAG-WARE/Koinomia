using Koinonia.Application.DTOs.Convite;
using Koinonia.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Koinonia.API.Controllers;

[Authorize]
public class ConvitesController : BaseController
{
    private readonly IConviteService _conviteService;

    public ConvitesController(IConviteService conviteService)
    {
        _conviteService = conviteService;
    }

    /// <summary>Envia um convite para um email (somente admin do grupo).</summary>
    [HttpPost("api/grupos/{grupoId:guid}/convites")]
    public async Task<IActionResult> Convidar(Guid grupoId, [FromBody] CriarConviteRequest request)
    {
        var adminId = ObterPessoaId();
        var convite = await _conviteService.ConvidarAsync(adminId, grupoId, request);
        return StatusCode(201, convite);
    }

    /// <summary>Lista todos os convites de um grupo (somente admin).</summary>
    [HttpGet("api/grupos/{grupoId:guid}/convites")]
    public async Task<IActionResult> ListarConvitesDoGrupo(Guid grupoId)
    {
        var adminId = ObterPessoaId();
        var convites = await _conviteService.ListarConvitesDoGrupoAsync(adminId, grupoId);
        return Ok(convites);
    }

    /// <summary>Lista os convites pendentes do usuário logado.</summary>
    [HttpGet("api/convites")]
    public async Task<IActionResult> ListarMeusConvites()
    {
        var pessoaId = ObterPessoaId();
        var convites = await _conviteService.ListarMeusConvitesAsync(pessoaId);
        return Ok(convites);
    }

    /// <summary>Aceita ou recusa um convite.</summary>
    [HttpPut("api/convites/{conviteId:int}")]
    public async Task<IActionResult> Responder(int conviteId, [FromBody] ResponderConviteRequest request)
    {
        var pessoaId = ObterPessoaId();
        var convite = await _conviteService.ResponderAsync(pessoaId, conviteId, request);
        return Ok(convite);
    }

    /// <summary>Cancela um convite pendente (somente admin do grupo).</summary>
    [HttpDelete("api/convites/{conviteId:int}")]
    public async Task<IActionResult> Cancelar(int conviteId)
    {
        var adminId = ObterPessoaId();
        await _conviteService.CancelarAsync(adminId, conviteId);
        return NoContent();
    }
}
