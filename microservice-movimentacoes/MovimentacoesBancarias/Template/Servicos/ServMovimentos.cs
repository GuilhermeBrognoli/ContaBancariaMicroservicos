using Exemplo;
using MovimentacoesBancarias.Servicos;

namespace MovimentacoesBancarias
{
    public class ServMovimentos
    {
        private readonly DataContext _dataContext;
        private readonly ContasClient _contasClient;

        public ServMovimentos(DataContext dataContext, ContasClient contasClient)
        {
            _dataContext = dataContext;
            _contasClient = contasClient;
        }

        public void RegistrarEntradas(RegistrarMovimentosDTO movimentosDto)
        {
            var conta = ValidarConta(movimentosDto.CodigoContaBancaria);

            var movimento = CriarMovimento(movimentosDto, EnumTipoOperacao.Entrada);
            _dataContext.Movimentos.Add(movimento);
            _dataContext.SaveChanges();

            _contasClient.AlterarSaldo(conta.Id, movimentosDto.Valor, movimentosDto.Descricao);
        }

        public void RegistrarSaidas(RegistrarMovimentosDTO movimentosDto)
        {
            var conta = ValidarConta(movimentosDto.CodigoContaBancaria);

            var movimento = CriarMovimento(movimentosDto, EnumTipoOperacao.Saida);
            _dataContext.Movimentos.Add(movimento);
            _dataContext.SaveChanges();

            _contasClient.AlterarSaldo(conta.Id, -movimentosDto.Valor, movimentosDto.Descricao);
        }

        public List<Movimentos> BuscarMovimentacoes()
        {
            return _dataContext.Movimentos.ToList();
        }

        private ContaDTO ValidarConta(int codigoContaBancaria)
        {
            var conta = _contasClient.BuscarConta(codigoContaBancaria);
            if (conta == null || !conta.Ativo)
            {
                throw new Exception("Conta bancaria invalida ou inativa.");
            }

            return conta;
        }

        private static Movimentos CriarMovimento(RegistrarMovimentosDTO movimentosDto, EnumTipoOperacao tipoOperacao)
        {
            return new Movimentos
            {
                Id = Guid.NewGuid(),
                Valor = movimentosDto.Valor,
                CodigoContaBancaria = movimentosDto.CodigoContaBancaria,
                Descricao = movimentosDto.Descricao,
                TipoOperacao = tipoOperacao,
                DataOperacao = DateTime.Now
            };
        }
    }
}
