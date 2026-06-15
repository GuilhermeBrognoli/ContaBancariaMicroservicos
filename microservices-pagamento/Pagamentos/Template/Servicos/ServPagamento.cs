using ContaBancaria.DTO;
using Exemplo;

namespace ContaBancaria.Servicos
{
    public class ServPagamentos
    {
        private readonly DataContext _context;
        private readonly ContasClient _contasClient;

        public ServPagamentos(DataContext context, ContasClient contasClient)
        {
            _context = context;
            _contasClient = contasClient;
        }

        public string RegistrarPagamento(PagamentoDTO dto)
        {
            var conta = _contasClient.BuscarConta(dto.ContaId);
            if (conta == null)
            {
                throw new Exception("Conta nao encontrada");
            }

            if (!conta.Ativo)
            {
                throw new Exception("Conta inativa");
            }

            if (conta.SaldoConta < dto.Valor)
            {
                throw new Exception("Saldo insuficiente");
            }

            var pagamento = new Pagamento
            {
                ContaId = dto.ContaId,
                Valor = dto.Valor,
                MetodoPagamento = dto.MetodoPagamento,
                DataPagamento = DateTime.Now,
                Pago = true
            };

            _context.Pagamentos.Add(pagamento);
            _context.SaveChanges();

            _contasClient.AlterarSaldo(dto.ContaId, -dto.Valor, $"Pagamento via {dto.MetodoPagamento}");
            return "Pagamento realizado com sucesso";
        }

        public List<Pagamento> ListarPagamentos()
        {
            return _context.Pagamentos.ToList();
        }
    }
}
