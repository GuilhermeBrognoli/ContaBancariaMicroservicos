using Microsoft.AspNetCore.Mvc;
using NotificacaoService.DTOs;
using NotificacaoService.Interfaces;

namespace NotificacaoService.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class NotificacoesController(INotificacaoService service) : ControllerBase
{
    // ─── Movimentações Bancárias ──────────────────────────────────────────────

    /// <summary>Recebe evento de movimentação bancária e gera notificação.</summary>
    [HttpPost("movimentacao")]
    [ProducesResponseType(typeof(NotificacaoResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErroResponseDto), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> NotificarMovimentacao([FromBody] NotificacaoMovimentacaoDto dto)
    {
        var resultado = await service.NotificarMovimentacaoAsync(dto);
        return CreatedAtAction(nameof(ListarPorUsuario), new { usuarioId = dto.UsuarioId }, resultado);
    }

    // ─── Solicitação de Cartão ────────────────────────────────────────────────

    /// <summary>Recebe evento de solicitação de cartão e gera notificação.</summary>
    [HttpPost("cartao")]
    [ProducesResponseType(typeof(NotificacaoResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErroResponseDto), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> NotificarCartao([FromBody] NotificacaoSolicitacaoCartaoDto dto)
    {
        var resultado = await service.NotificarSolicitacaoCartaoAsync(dto);
        return CreatedAtAction(nameof(ListarPorUsuario), new { usuarioId = dto.UsuarioId }, resultado);
    }

    // ─── Pagamentos ───────────────────────────────────────────────────────────

    /// <summary>Recebe evento de pagamento e gera notificação.</summary>
    [HttpPost("pagamento")]
    [ProducesResponseType(typeof(NotificacaoResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErroResponseDto), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> NotificarPagamento([FromBody] NotificacaoPagamentoDto dto)
    {
        var resultado = await service.NotificarPagamentoAsync(dto);
        return CreatedAtAction(nameof(ListarPorUsuario), new { usuarioId = dto.UsuarioId }, resultado);
    }

    // ─── Conta ────────────────────────────────────────────────────────────────

    /// <summary>Recebe evento de conta e gera notificação.</summary>
    [HttpPost("conta")]
    [ProducesResponseType(typeof(NotificacaoResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErroResponseDto), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> NotificarConta([FromBody] NotificacaoContaDto dto)
    {
        var resultado = await service.NotificarContaAsync(dto);
        return CreatedAtAction(nameof(ListarPorUsuario), new { usuarioId = dto.UsuarioId }, resultado);
    }

    // ─── Histórico ────────────────────────────────────────────────────────────

    /// <summary>Retorna todas as notificações de um usuário.</summary>
    [HttpGet("usuario/{usuarioId}")]
    [ProducesResponseType(typeof(IEnumerable<NotificacaoResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ListarPorUsuario(string usuarioId)
    {
        var notificacoes = await service.ListarPorUsuarioAsync(usuarioId);
        return Ok(notificacoes);
    }
}
