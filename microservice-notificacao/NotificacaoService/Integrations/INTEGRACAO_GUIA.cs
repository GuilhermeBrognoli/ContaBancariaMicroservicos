// ════════════════════════════════════════════════════════════════════════════
//  GUIA DE INTEGRAÇÃO — NotificacaoService
//
//  Cole os trechos abaixo em cada microservice correspondente.
//  Cada seção mostra:
//    1. Como registrar o HttpClient no Program.cs
//    2. Como injetar e chamar o NotificacaoHttpClient no seu Service/Controller
// ════════════════════════════════════════════════════════════════════════════


// ─────────────────────────────────────────────────────────────────────────────
//  1. MICROSERVICE — MovimentacoesBancarias
// ─────────────────────────────────────────────────────────────────────────────

/*  Program.cs — adicione junto ao builder.Services:

    builder.Services.AddHttpClient<NotificacaoHttpClient>(client =>
    {
        client.BaseAddress = new Uri(
            builder.Configuration["Microservices:Notificacao:BaseUrl"]!);
        client.Timeout = TimeSpan.FromSeconds(10);
    });
*/

/*  MovimentacoesService.cs — exemplo de uso:

    public class MovimentacoesService(
        IMovimentacaoRepository repo,
        NotificacaoHttpClient notificacaoClient)
    {
        public async Task<Movimentacao> RealizarDebito(MovimentacaoDto dto)
        {
            var movimentacao = await repo.SalvarAsync(dto);

            // 👇 Notifica após salvar — não bloqueia o fluxo em caso de falha
            _ = notificacaoClient.NotificarMovimentacaoAsync(
                usuarioId        : dto.UsuarioId,
                email            : dto.Email,
                tipoMovimentacao : "Débito",
                valor            : dto.Valor,
                saldoAtual       : movimentacao.SaldoAtual,
                numeroConta      : dto.NumeroConta
            );

            return movimentacao;
        }
    }
*/


// ─────────────────────────────────────────────────────────────────────────────
//  2. MICROSERVICE — SolicitarCartao
// ─────────────────────────────────────────────────────────────────────────────

/*  Program.cs — mesmo registro acima (basta trocar o nome do named client se usar mais de um).

    builder.Services.AddHttpClient<NotificacaoHttpClient>(client =>
    {
        client.BaseAddress = new Uri(
            builder.Configuration["Microservices:Notificacao:BaseUrl"]!);
    });
*/

/*  CartaoService.cs — exemplo de uso:

    public class CartaoService(
        ICartaoRepository repo,
        NotificacaoHttpClient notificacaoClient)
    {
        public async Task<Cartao> AtualizarStatus(AtualizarStatusCartaoDto dto)
        {
            var cartao = await repo.AtualizarStatusAsync(dto);

            _ = notificacaoClient.NotificarSolicitacaoCartaoAsync(
                usuarioId  : cartao.UsuarioId,
                email      : cartao.Email,
                tipoCartao : cartao.Tipo,           // "Débito" | "Crédito" | "Virtual"
                status     : cartao.Status,          // "Aprovado" | "Reprovado" | "EmAnalise"
                motivo     : cartao.MotivoRecusa     // null se aprovado
            );

            return cartao;
        }
    }
*/


// ─────────────────────────────────────────────────────────────────────────────
//  3. MICROSERVICE — Pagamentos
// ─────────────────────────────────────────────────────────────────────────────

/*  PagamentosService.cs — exemplo de uso:

    public class PagamentosService(
        IPagamentoRepository repo,
        NotificacaoHttpClient notificacaoClient)
    {
        public async Task<Pagamento> ProcessarPagamento(PagamentoDto dto)
        {
            var pagamento = await repo.ProcessarAsync(dto);

            _ = notificacaoClient.NotificarPagamentoAsync(
                usuarioId        : pagamento.UsuarioId,
                email            : pagamento.Email,
                descricao        : pagamento.Descricao,
                valor            : pagamento.Valor,
                statusPagamento  : pagamento.Status,            // "Confirmado" | "Recusado"
                codigoTransacao  : pagamento.CodigoTransacao
            );

            return pagamento;
        }
    }
*/


// ─────────────────────────────────────────────────────────────────────────────
//  4. MICROSERVICE — Conta
// ─────────────────────────────────────────────────────────────────────────────

/*  ContaService.cs — exemplo de uso (múltiplos eventos):

    public class ContaService(
        IContaRepository repo,
        NotificacaoHttpClient notificacaoClient)
    {
        public async Task<Conta> CriarConta(CriarContaDto dto)
        {
            var conta = await repo.CriarAsync(dto);

            _ = notificacaoClient.NotificarContaAsync(
                usuarioId    : conta.UsuarioId,
                email        : conta.Email,
                tipoEvento   : "ContaCriada",
                numeroConta  : conta.Numero,
                detalhe      : null
            );

            return conta;
        }

        public async Task BloquearConta(string contaId, string motivo)
        {
            var conta = await repo.BloquearAsync(contaId);

            _ = notificacaoClient.NotificarContaAsync(
                usuarioId    : conta.UsuarioId,
                email        : conta.Email,
                tipoEvento   : "ContaBloqueada",
                numeroConta  : conta.Numero,
                detalhe      : motivo
            );
        }
    }
*/


// ─────────────────────────────────────────────────────────────────────────────
//  appsettings.json — adicione em CADA microservice:
// ─────────────────────────────────────────────────────────────────────────────

/*
  "Microservices": {
    "Notificacao": {
      "BaseUrl": "http://localhost:5005"
    }
  }
*/
