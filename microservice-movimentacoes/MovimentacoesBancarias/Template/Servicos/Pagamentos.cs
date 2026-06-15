namespace Pagamentos
{
    public class Pagamentos
    {
        public int Id { get; set; }

        public int CodigoContaBancaria { get; set; }

        public decimal Valor { get; set; }

        public string Descricao { get; set; } = string.Empty;

        public string FormaPagamento { get; set; } = string.Empty;

        public DateTime DataPagamento { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}
