using ContaBancaria;
using ContaBancaria.DTO;
using Exemplo;

namespace Servicos
{
    public class ContaDomain
    {
        private readonly DataContext _dataContext;

        public ContaDomain(DataContext dataContext)
        {
            _dataContext = dataContext;
        }

        public void Inserir(InserirContaDTO dadosDaInsercao)
        {
            if (string.IsNullOrWhiteSpace(dadosDaInsercao.NumeroConta))
            {
                throw new Exception("Falta informar o numero da conta");
            }

            var conta = new Conta
            {
                Titular = dadosDaInsercao.Titular,
                TipoConta = dadosDaInsercao.TipoConta,
                NumeroConta = dadosDaInsercao.NumeroConta,
                SaldoConta = dadosDaInsercao.SaldoInicial,
                Ativo = true
            };

            _dataContext.Contas.Add(conta);
            _dataContext.SaveChanges();
        }

        public void Alterar(int id, EditarContaDTO dadosAlteracao)
        {
            var conta = BuscarPorId(id);
            conta.Titular = dadosAlteracao.Titular;
            conta.TipoConta = dadosAlteracao.TipoConta;
            _dataContext.SaveChanges();
        }

        public List<Conta> BuscarContas()
        {
            return _dataContext.Contas.ToList();
        }

        public Conta BuscarPorId(int id)
        {
            var conta = _dataContext.Contas.FirstOrDefault(p => p.Id == id);
            if (conta == null)
            {
                throw new Exception("Conta nao encontrada");
            }

            return conta;
        }

        public void Inativar(int id)
        {
            var conta = BuscarPorId(id);
            conta.Ativo = false;
            _dataContext.SaveChanges();
        }

        public Conta AlterarSaldo(int id, AlterarSaldoDTO dadosAlteracao)
        {
            var conta = BuscarPorId(id);
            if (!conta.Ativo)
            {
                throw new Exception("Conta inativa");
            }

            var novoSaldo = conta.SaldoConta + dadosAlteracao.Valor;
            if (novoSaldo < 0)
            {
                throw new Exception("Saldo insuficiente");
            }

            conta.SaldoConta = novoSaldo;
            _dataContext.SaveChanges();
            return conta;
        }
    }
}
