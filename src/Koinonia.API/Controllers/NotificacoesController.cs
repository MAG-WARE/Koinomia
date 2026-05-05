using Koinonia.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Koinonia.API.Controllers;

[Route("api/notificacoes")]
[Authorize]
public class NotificacoesController : BaseController
{
    private readonly INotificacaoService _notificacaoService;

    public NotificacoesController(INotificacaoService notificacaoService)
    {
        _notificacaoService = notificacaoService;
    }

    /// <summary>Lista as notificações do usuário com paginação.</summary>
    [HttpGet]
    public async Task<IActionResult> Listar(
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanhoPagina = 20)
    {
        var usuarioId = ObterPessoaId();
        var resumo = await _notificacaoService.ListarAsync(usuarioId, pagina, tamanhoPagina);
        return Ok(resumo);
    }

    /// <summary>Marca uma notificação específica como lida.</summary>
    [HttpPut("{notificacaoId:int}/lida")]
    public async Task<IActionResult> MarcarComoLida(int notificacaoId)
    {
        var usuarioId = ObterPessoaId();
        await _notificacaoService.MarcarComoLidaAsync(usuarioId, notificacaoId);
        return NoContent();
    }

    /// <summary>Marca todas as notificações do usuário como lidas.</summary>
    [HttpPut("lidas")]
    public async Task<IActionResult> MarcarTodasComoLidas()
    {
        var usuarioId = ObterPessoaId();
        await _notificacaoService.MarcarTodasComoLidasAsync(usuarioId);
        return NoContent();
    }

    /// <summary>Deleta uma notificação específica.</summary>
    [HttpDelete("{notificacaoId:int}")]
    public async Task<IActionResult> Deletar(int notificacaoId)
    {
        var usuarioId = ObterPessoaId();
        await _notificacaoService.DeletarAsync(usuarioId, notificacaoId);
        return NoContent();
    }
}
