using Koinonia.Application.DTOs.Group;
using Koinonia.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Koinonia.API.Controllers;

[Route("api/grupos")]
[Authorize]
public class GruposController : BaseController
{
    private readonly IGrupoService _grupoService;
    private readonly IAnotacaoService _anotacaoService;

    public GruposController(IGrupoService grupoService, IAnotacaoService anotacaoService)
    {
        _grupoService = grupoService;
        _anotacaoService = anotacaoService;
    }

    /// <summary>Cria um novo grupo.</summary>
    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CriarGrupoRequest request)
    {
        var pessoaId = ObterPessoaId();
        var grupo = await _grupoService.CriarAsync(pessoaId, request);
        return CreatedAtAction(nameof(ObterPorId), new { grupoId = grupo.GrupoID }, grupo);
    }

    /// <summary>Lista todos os grupos que o usuário participa.</summary>
    [HttpGet]
    public async Task<IActionResult> ListarMeusGrupos()
    {
        var pessoaId = ObterPessoaId();
        var grupos = await _grupoService.ListarMeusGruposAsync(pessoaId);
        return Ok(grupos);
    }

    /// <summary>Retorna os detalhes de um grupo específico.</summary>
    [HttpGet("{grupoId:guid}")]
    public async Task<IActionResult> ObterPorId(Guid grupoId)
    {
        var pessoaId = ObterPessoaId();
        var grupo = await _grupoService.ObterPorIdAsync(pessoaId, grupoId);
        return Ok(grupo);
    }

    /// <summary>Atualiza os dados de um grupo (somente admin).</summary>
    [HttpPut("{grupoId:guid}")]
    public async Task<IActionResult> Atualizar(Guid grupoId, [FromBody] AtualizarGrupoRequest request)
    {
        var pessoaId = ObterPessoaId();
        var grupo = await _grupoService.AtualizarAsync(pessoaId, grupoId, request);
        return Ok(grupo);
    }

    /// <summary>Deleta um grupo (somente o criador).</summary>
    [HttpDelete("{grupoId:guid}")]
    public async Task<IActionResult> Deletar(Guid grupoId)
    {
        var pessoaId = ObterPessoaId();
        await _grupoService.DeletarAsync(pessoaId, grupoId);
        return NoContent();
    }

    /// <summary>Lista os membros de um grupo.</summary>
    [HttpGet("{grupoId:guid}/membros")]
    public async Task<IActionResult> ListarMembros(Guid grupoId)
    {
        var pessoaId = ObterPessoaId();
        var membros = await _grupoService.ListarMembrosAsync(pessoaId, grupoId);
        return Ok(membros);
    }

    /// <summary>Sai do grupo (o criador não pode sair).</summary>
    [HttpDelete("{grupoId:guid}/membros/me")]
    public async Task<IActionResult> SairDoGrupo(Guid grupoId)
    {
        var pessoaId = ObterPessoaId();
        await _grupoService.SairDoGrupoAsync(pessoaId, grupoId);
        return NoContent();
    }

    /// <summary>Remove um membro do grupo (somente admin).</summary>
    [HttpDelete("{grupoId:guid}/membros/{membroId:int}")]
    public async Task<IActionResult> RemoverMembro(Guid grupoId, int membroId)
    {
        var adminId = ObterPessoaId();
        await _grupoService.RemoverMembroAsync(adminId, grupoId, membroId);
        return NoContent();
    }

    /// <summary>Lista as anotações públicas de um grupo.</summary>
    [HttpGet("{grupoId:guid}/anotacoes")]
    public async Task<IActionResult> ObterAnotacoesDoGrupo(Guid grupoId)
    {
        var pessoaId = ObterPessoaId();
        var anotacoes = await _anotacaoService.ObterPorGrupoAsync(pessoaId, grupoId);
        return Ok(anotacoes);
    }
}
