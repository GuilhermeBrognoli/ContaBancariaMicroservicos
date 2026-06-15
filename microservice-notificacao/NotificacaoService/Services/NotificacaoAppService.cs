using NotificacaoService.DTOs;
using NotificacaoService.Interfaces;
using NotificacaoService.Models;

namespace NotificacaoService.Services;

public class NotificacaoAppService(
    INotificacaoRepository repository,
    ILogger<NotificacaoAppService> logger) : INotificacaoService
{
    // ─── Movimentações ────────────────────────────────────────────────────────

    public async Task<NotificacaoResponseDto> NotificarMovimentacaoAsync(NotificacaoMovimentacaoDto dto)
    {
        var sinal = dto.TipoMovimentacao.Equals("Crédito", StringComparison.OrdinalIgnoreCase) ? "+" : "-";
        var notificacao = new Notificacao
        {
            DestinatarioId = dto.UsuarioId,
            DestinatarioEmail = dto.Email,
            Tipo = TipoNotificacao.MovimentacaoBancaria,
            Titulo = $"{dto.TipoMovimentacao} realizado na conta {dto.NumeroConta}",
            Mensagem = $"Uma movimentação de {sinal}R$ {dto.Valor:N2} foi registrada em {dto.RealizadoEm:dd/MM/yyyy HH:mm}. " +
                       $"Saldo atual: R$ {dto.SaldoAtual:N2}.",
            Metadados = new Dictionary<string, string>
            {
                { "TipoMovimentacao", dto.TipoMovimentacao },
                { "Valor", dto.Valor.ToString("N2") },
                { "SaldoAtual", dto.SaldoAtual.ToString("N2") },
                { "NumeroConta", dto.NumeroConta }
            }
        };

        return await ProcessarNotificacaoAsync(notificacao);
    }

    // ─── Solicitação de Cartão ────────────────────────────────────────────────

    public async Task<NotificacaoResponseDto> NotificarSolicitacaoCartaoAsync(NotificacaoSolicitacaoCartaoDto dto)
    {
        var titulo = dto.Status switch
        {
            "Aprovado"   => $"Cartão {dto.TipoCartao} aprovado!",
            "Reprovado"  => $"Solicitação de cartão {dto.TipoCartao} recusada",
            _            => $"Cartão {dto.TipoCartao} em análise"
        };

        var mensagem = dto.Status switch
        {
            "Aprovado"  => $"Sua solicitação de cartão {dto.TipoCartao} foi aprovada. Em breve você receberá mais informações.",
            "Reprovado" => $"Sua solicitação de cartão {dto.TipoCartao} foi recusada. Motivo: {dto.Motivo ?? "Não informado"}.",
            _           => $"Sua solicitação de cartão {dto.TipoCartao} está em análise. Aguarde o retorno."
        };

        var notificacao = new Notificacao
        {
            DestinatarioId = dto.UsuarioId,
            DestinatarioEmail = dto.Email,
            Tipo = TipoNotificacao.SolicitacaoCartao,
            Titulo = titulo,
            Mensagem = mensagem,
            Metadados = new Dictionary<string, string>
            {
                { "TipoCartao", dto.TipoCartao },
                { "Status", dto.Status },
                { "Motivo", dto.Motivo ?? string.Empty }
            }
        };

        return await ProcessarNotificacaoAsync(notificacao);
    }

    // ─── Pagamentos ───────────────────────────────────────────────────────────

    public async Task<NotificacaoResponseDto> NotificarPagamentoAsync(NotificacaoPagamentoDto dto)
    {
        var titulo = dto.Status switch
        {
            "Confirmado" => $"Pagamento confirmado — R$ {dto.Valor:N2}",
            "Recusado"   => $"Pagamento recusado — R$ {dto.Valor:N2}",
            _            => $"Pagamento pendente — R$ {dto.Valor:N2}"
        };

        var mensagem = dto.Status switch
        {
            "Confirmado" => $"Pagamento de R$ {dto.Valor:N2} para '{dto.Descricao}' confirmado em {dto.RealizadoEm:dd/MM/yyyy HH:mm}. " +
                            $"Código da transação: {dto.CodigoTransacao}.",
            "Recusado"   => $"O pagamento de R$ {dto.Valor:N2} para '{dto.Descricao}' foi recusado. Entre em contato com o suporte.",
            _            => $"O pagamento de R$ {dto.Valor:N2} para '{dto.Descricao}' está pendente de processamento."
        };

        var notificacao = new Notificacao
        {
            DestinatarioId = dto.UsuarioId,
            DestinatarioEmail = dto.Email,
            Tipo = TipoNotificacao.Pagamento,
            Titulo = titulo,
            Mensagem = mensagem,
            Metadados = new Dictionary<string, string>
            {
                { "Descricao", dto.Descricao },
                { "Valor", dto.Valor.ToString("N2") },
                { "Status", dto.Status },
                { "CodigoTransacao", dto.CodigoTransacao ?? string.Empty }
            }
        };

        return await ProcessarNotificacaoAsync(notificacao);
    }

    // ─── Conta ────────────────────────────────────────────────────────────────

    public async Task<NotificacaoResponseDto> NotificarContaAsync(NotificacaoContaDto dto)
    {
        var titulo = dto.TipoEvento switch
        {
            "ContaCriada"     => $"Conta {dto.NumeroConta} criada com sucesso",
            "ContaBloqueada"  => $"Conta {dto.NumeroConta} bloqueada",
            "ContaEncerrada"  => $"Conta {dto.NumeroConta} encerrada",
            "LimiteAlterado"  => $"Limite da conta {dto.NumeroConta} atualizado",
            _                 => $"Atualização na conta {dto.NumeroConta}"
        };

        var mensagem = dto.TipoEvento switch
        {
            "ContaCriada"    => $"Sua conta bancária {dto.NumeroConta} foi criada com sucesso em {dto.OcorridoEm:dd/MM/yyyy HH:mm}. Bem-vindo!",
            "ContaBloqueada" => $"Sua conta {dto.NumeroConta} foi bloqueada em {dto.OcorridoEm:dd/MM/yyyy HH:mm}. {dto.Detalhe ?? "Entre em contato com o suporte."}",
            "ContaEncerrada" => $"Sua conta {dto.NumeroConta} foi encerrada em {dto.OcorridoEm:dd/MM/yyyy HH:mm}. {dto.Detalhe}",
            "LimiteAlterado" => $"O limite da sua conta {dto.NumeroConta} foi atualizado em {dto.OcorridoEm:dd/MM/yyyy HH:mm}. {dto.Detalhe}",
            _                => $"Houve uma atualização na sua conta {dto.NumeroConta}: {dto.Detalhe}"
        };

        var notificacao = new Notificacao
        {
            DestinatarioId = dto.UsuarioId,
            DestinatarioEmail = dto.Email,
            Tipo = TipoNotificacao.Conta,
            Titulo = titulo,
            Mensagem = mensagem,
            Metadados = new Dictionary<string, string>
            {
                { "TipoEvento", dto.TipoEvento },
                { "NumeroConta", dto.NumeroConta },
                { "Detalhe", dto.Detalhe ?? string.Empty }
            }
        };

        return await ProcessarNotificacaoAsync(notificacao);
    }

    // ─── Histórico ────────────────────────────────────────────────────────────

    public async Task<IEnumerable<NotificacaoResponseDto>> ListarPorUsuarioAsync(string usuarioId)
    {
        var notificacoes = await repository.ListarPorUsuarioAsync(usuarioId);
        return notificacoes.Select(MapToResponse);
    }

    // ─── Privado ──────────────────────────────────────────────────────────────

    private async Task<NotificacaoResponseDto> ProcessarNotificacaoAsync(Notificacao notificacao)
    {
        try
        {
            var salva = await repository.SalvarAsync(notificacao);

            // Aqui você pode adicionar envio real (e-mail, push, SMS, etc.)
            // Por enquanto registra e marca como enviada
            logger.LogInformation(
                "[Notificacao] {Tipo} para {Email} — {Titulo}",
                salva.Tipo, salva.DestinatarioEmail, salva.Titulo);

            salva.Status = StatusNotificacao.Enviada;
            salva.EnviadoEm = DateTime.UtcNow;
            await repository.AtualizarAsync(salva);

            return MapToResponse(salva);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro ao processar notificação para {Email}", notificacao.DestinatarioEmail);
            notificacao.Status = StatusNotificacao.Falhou;
            notificacao.Erro = ex.Message;
            await repository.AtualizarAsync(notificacao);
            throw;
        }
    }

    private static NotificacaoResponseDto MapToResponse(Notificacao n) =>
        new(n.Id, n.Titulo, n.Mensagem, n.Tipo, n.Status, n.CriadoEm, n.EnviadoEm);
}
