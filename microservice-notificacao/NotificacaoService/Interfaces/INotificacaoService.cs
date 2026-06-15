using NotificacaoService.DTOs;
using NotificacaoService.Models;

namespace NotificacaoService.Interfaces;

public interface INotificacaoService
{
    Task<NotificacaoResponseDto> NotificarMovimentacaoAsync(NotificacaoMovimentacaoDto dto);
    Task<NotificacaoResponseDto> NotificarSolicitacaoCartaoAsync(NotificacaoSolicitacaoCartaoDto dto);
    Task<NotificacaoResponseDto> NotificarPagamentoAsync(NotificacaoPagamentoDto dto);
    Task<NotificacaoResponseDto> NotificarContaAsync(NotificacaoContaDto dto);
    Task<IEnumerable<NotificacaoResponseDto>> ListarPorUsuarioAsync(string usuarioId);
}

public interface INotificacaoRepository
{
    Task<Notificacao> SalvarAsync(Notificacao notificacao);
    Task<IEnumerable<Notificacao>> ListarPorUsuarioAsync(string usuarioId);
    Task AtualizarAsync(Notificacao notificacao);
}
