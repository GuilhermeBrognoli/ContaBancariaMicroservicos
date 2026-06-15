namespace NotificacaoService.Integrations;

// ════════════════════════════════════════════════════════════════════════════
//  Cliente HTTP reutilizável — copie este arquivo para cada microservice
//  que precisar chamar o NotificacaoService.
// ════════════════════════════════════════════════════════════════════════════

public class NotificacaoHttpClient(HttpClient http, ILogger<NotificacaoHttpClient> logger)
{
    // ─── Movimentações ────────────────────────────────────────────────────────

    public async Task NotificarMovimentacaoAsync(
        string usuarioId, string email,
        string tipoMovimentacao, decimal valor,
        decimal saldoAtual, string numeroConta)
    {
        var payload = new
        {
            usuarioId,
            email,
            tipoMovimentacao,
            valor,
            saldoAtual,
            numeroConta,
            realizadoEm = DateTime.UtcNow
        };

        await PostAsync("api/notificacoes/movimentacao", payload);
    }

    // ─── Solicitação de Cartão ────────────────────────────────────────────────

    public async Task NotificarSolicitacaoCartaoAsync(
        string usuarioId, string email,
        string tipoCartao, string status, string? motivo = null)
    {
        var payload = new
        {
            usuarioId,
            email,
            tipoCartao,
            status,
            motivo,
            solicitadoEm = DateTime.UtcNow
        };

        await PostAsync("api/notificacoes/cartao", payload);
    }

    // ─── Pagamentos ───────────────────────────────────────────────────────────

    public async Task NotificarPagamentoAsync(
        string usuarioId, string email,
        string descricao, decimal valor,
        string statusPagamento, string? codigoTransacao = null)
    {
        var payload = new
        {
            usuarioId,
            email,
            descricao,
            valor,
            status = statusPagamento,
            codigoTransacao,
            realizadoEm = DateTime.UtcNow
        };

        await PostAsync("api/notificacoes/pagamento", payload);
    }

    // ─── Conta ────────────────────────────────────────────────────────────────

    public async Task NotificarContaAsync(
        string usuarioId, string email,
        string tipoEvento, string numeroConta, string? detalhe = null)
    {
        var payload = new
        {
            usuarioId,
            email,
            tipoEvento,
            numeroConta,
            detalhe,
            ocorridoEm = DateTime.UtcNow
        };

        await PostAsync("api/notificacoes/conta", payload);
    }

    // ─── Interno ──────────────────────────────────────────────────────────────

    private async Task PostAsync(string endpoint, object payload)
    {
        try
        {
            var response = await http.PostAsJsonAsync(endpoint, payload);

            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync();
                logger.LogWarning(
                    "[NotificacaoClient] Falha ao chamar {Endpoint}: {Status} — {Body}",
                    endpoint, response.StatusCode, body);
            }
        }
        catch (HttpRequestException ex)
        {
            // Notificação não deve derrubar o fluxo principal
            logger.LogError(ex, "[NotificacaoClient] Erro HTTP ao chamar {Endpoint}", endpoint);
        }
    }
}
