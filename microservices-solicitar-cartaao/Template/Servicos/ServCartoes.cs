using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ContaBancaria.DTO;

namespace ContaBancaria.Servicos
{
    public class ServCartoes
    {
        private static List<Cartao> _cartoes = new();
        private static int _proximoId = 1;

        public Cartao SolicitarCartao(SolicitarCartaoDTO dto)
        {
            if (dto.CodigoContaBancaria <= 0)
                throw new Exception("Conta bancária inválida.");

            if (string.IsNullOrWhiteSpace(dto.Titular))
                throw new Exception("Titular obrigatório.");

            if (dto.Limite <= 0)
                throw new Exception("Limite deve ser maior que zero.");

            var cartao = new Cartao
            {
                Id = _proximoId++,
                CodigoContaBancaria = dto.CodigoContaBancaria,
                Titular = dto.Titular,
                Limite = dto.Limite,
                LimiteDisponivel = dto.Limite,
                Numero = GerarNumeroCartao(),
                Ativo = true
            };

            _cartoes.Add(cartao);

            return cartao;
        }
        public List<Cartao> Listar()
        {
            return _cartoes;
        }

        public Cartao Consultar(int id)
        {
            var cartao = _cartoes.FirstOrDefault(c => c.Id == id);

            if (cartao == null)
                throw new Exception("Cartão não encontrado.");

            return cartao;
        }

        public void Bloquear(int id)
        {
            var cartao = Consultar(id);
            cartao.Ativo = false;
        }

        public void Desbloquear(int id)
        {
            var cartao = Consultar(id);
            cartao.Ativo = true;
        }

        private string GerarNumeroCartao()
        {
            var random = new Random();
            return $"4000{random.Next(1000, 9999)}{random.Next(1000, 9999)}{random.Next(1000, 9999)}";
        }
    }
}
