using System.Net.Http.Json;

namespace MovimentacoesBancarias
{
    public class ContaDTO
    {
        public int Id { get; set; }
        public string Titular { get; set; } = string.Empty;
        public string NumeroConta { get; set; } = string.Empty;
        public decimal SaldoConta { get; set; }
        public bool Ativo { get; set; }
    }

    public class AlterarSaldoDTO
    {
        public decimal Valor { get; set; }
        public string Descricao { get; set; } = string.Empty;
    }

    public class ContasClient
    {
        private readonly HttpClient _httpClient;

        public ContasClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public ContaDTO? BuscarConta(int codigoConta)
        {
            var response = _httpClient.GetAsync($"api/Contas/{codigoConta}").Result;
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            return response.Content.ReadFromJsonAsync<ContaDTO>().Result;
        }

        public void AlterarSaldo(int codigoConta, decimal valor, string descricao)
        {
            var payload = new AlterarSaldoDTO
            {
                Valor = valor,
                Descricao = descricao
            };

            var response = _httpClient.PutAsJsonAsync($"api/Contas/{codigoConta}/saldo", payload).Result;
            if (!response.IsSuccessStatusCode)
            {
                var mensagem = response.Content.ReadAsStringAsync().Result;
                throw new Exception($"Nao foi possivel alterar o saldo da conta: {mensagem}");
            }
        }
    }
}
