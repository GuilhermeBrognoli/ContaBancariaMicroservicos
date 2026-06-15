using NotificacaoService.Models;

namespace NotificacaoService.DTOs;

// ─── Entrada ──────────────────────────────────────────────────────────────────

public record NotificacaoMovimentacaoDto(
    string UsuarioId,
    string Email,
    string TipoMovimentacao,   // "Débito" | "Crédito"
    decimal Valor,
    decimal SaldoAtual,
    string NumeroConta,
    DateTime RealizadoEm
);

public record NotificacaoSolicitacaoCartaoDto(
    string UsuarioId,
    string Email,
    string TipoCartao,         // "Débito" | "Crédito" | "Virtual"
    string Status,             // "EmAnalise" | "Aprovado" | "Reprovado"
    string? Motivo,
    DateTime SolicitadoEm
);

public record NotificacaoPagamentoDto(
    string UsuarioId,
    string Email,
    string Descricao,
    decimal Valor,
    string Status,             // "Confirmado" | "Recusado" | "Pendente"
    string? CodigoTransacao,
    DateTime RealizadoEm
);

public record NotificacaoContaDto(
    string UsuarioId,
    string Email,
    string TipoEvento,         // "ContaCriada" | "ContaBloqueada" | "ContaEncerrada" | "LimiteAlterado"
    string NumeroConta,
    string? Detalhe,
    DateTime OcorridoEm
);

// ─── Saída ────────────────────────────────────────────────────────────────────

public record NotificacaoResponseDto(
    Guid Id,
    string Titulo,
    string Mensagem,
    TipoNotificacao Tipo,
    StatusNotificacao Status,
    DateTime CriadoEm,
    DateTime? EnviadoEm
);

public record ErroResponseDto(
    string Codigo,
    string Mensagem,
    IEnumerable<string>? Detalhes = null
);
