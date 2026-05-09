using Koinonia.Application.DTOs.Anotacao;
using Koinonia.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Koinonia.API.Controllers;

[Route("api/anotacoes")]
[Authorize]
public class AnotacoesController : BaseController
{
    private readonly IAnotacaoService _anotacaoService;

    public AnotacoesController(IAnotacaoService anotacaoService)
    {
        _anotacaoService = anotacaoService;
    }

    /// <summary>Cria uma nova anotação bíblica.</summary>
    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CriarAnotacaoRequest request)
    {
        var pessoaId = ObterPessoaId();
        var anotacao = await _anotacaoService.CriarAsync(pessoaId, request);
        return CreatedAtAction(nameof(ObterMinhas), anotacao);
    }

    /// <summary>Lista as anotações do usuário logado.</summary>
    [HttpGet("minhas")]
    public async Task<IActionResult> ObterMinhas()
    {
        var pessoaId = ObterPessoaId();
        var anotacoes = await _anotacaoService.ObterMinhasAsync(pessoaId);
        return Ok(anotacoes);
    }

    /// <summary>Retorna anotações de um versículo (privadas do usuário + públicas dos seus grupos).</summary>
    [HttpGet("versiculo")]
    public async Task<IActionResult> ObterPorVersiculo(
        [FromQuery] int livroId,
        [FromQuery] int capitulo,
        [FromQuery] int versiculo)
    {
        var pessoaId = ObterPessoaId();
        var anotacoes = await _anotacaoService.ObterPorVersiculoAsync(pessoaId, livroId, capitulo, versiculo);
        return Ok(anotacoes);
    }

    /// <summary>Atualiza uma anotação (somente o autor).</summary>
    [HttpPut("{anotacaoId:guid}")]
    public async Task<IActionResult> Atualizar(Guid anotacaoId, [FromBody] AtualizarAnotacaoRequest request)
    {
        var pessoaId = ObterPessoaId();
        var anotacao = await _anotacaoService.AtualizarAsync(pessoaId, anotacaoId, request);
        return Ok(anotacao);
    }

    /// <summary>Deleta uma anotação (somente o autor).</summary>
    [HttpDelete("{anotacaoId:guid}")]
    public async Task<IActionResult> Deletar(Guid anotacaoId)
    {
        var pessoaId = ObterPessoaId();
        await _anotacaoService.DeletarAsync(pessoaId, anotacaoId);
        return NoContent();
    }

    /// <summary>Toggle de reação. Se já reagiu com esse tipo, remove; senão, adiciona.</summary>
    [HttpPost("{anotacaoId:guid}/reacoes")]
    public async Task<IActionResult> ToggleReacao(Guid anotacaoId, [FromBody] AdicionarReacaoRequest request)
    {
        var pessoaId = ObterPessoaId();
        await _anotacaoService.ToggleReacaoAsync(pessoaId, anotacaoId, request.Tipo);
        return NoContent();
    }
}
