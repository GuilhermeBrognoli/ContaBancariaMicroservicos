using Exemplo;
using MovimentacoesBancarias;

namespace Pagamentos
{
    public interface IServPagamento
    {
        void RegistrarPagamento(RegistrarPagamentoDTO pagamentoDto);
        List<Pagamentos> BuscarPagamentos();
    }

    public class ServPagamento : IServPagamento
    {
        private readonly DataContext _dataContext;
        private readonly ContasClient _contasClient;

        public ServPagamento(DataContext dataContext, ContasClient contasClient)
        {
            _dataContext = dataContext;
            _contasClient = contasClient;
        }

        public void RegistrarPagamento(RegistrarPagamentoDTO pagamentoDto)
        {
            var conta = _contasClient.BuscarConta(pagamentoDto.CodigoContaBancaria);
            if (conta == null || !conta.Ativo)
            {
                throw new Exception("Conta bancaria invalida ou inativa.");
            }

            var pagamento = new Pagamentos
            {
                Valor = pagamentoDto.Valor,
                CodigoContaBancaria = pagamentoDto.CodigoContaBancaria,
                Descricao = pagamentoDto.Descricao,
                FormaPagamento = pagamentoDto.FormaPagamento,
                DataPagamento = DateTime.Now,
                Status = "Pago"
            };

            _dataContext.Pagamentos.Add(pagamento);
            _dataContext.SaveChanges();

            _contasClient.AlterarSaldo(conta.Id, -pagamentoDto.Valor, pagamentoDto.Descricao);
        }

        public List<Pagamentos> BuscarPagamentos()
        {
            return _dataContext.Pagamentos.ToList();
        }
    }

    public enum EnumFormaPagamento
    {
        Pix,
        CartaoCredito,
        CartaoDebito,
        Boleto,
        Transferencia
    }
}
