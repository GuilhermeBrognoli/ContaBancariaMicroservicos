namespace ContaBancaria.DTO
{
    public class InserirContaDTO
    {
        public string Titular { get; set; } = string.Empty;
        public string NumeroConta { get; set; } = string.Empty;
        public EnumTipoConta TipoConta { get; set; }
        public decimal SaldoInicial { get; set; }
    }

    public class EditarContaDTO
    {
        public string Titular { get; set; } = string.Empty;
        public EnumTipoConta TipoConta { get; set; }
    }

    public class AlterarSaldoDTO
    {
        public decimal Valor { get; set; }
        public string Descricao { get; set; } = string.Empty;
    }
}
