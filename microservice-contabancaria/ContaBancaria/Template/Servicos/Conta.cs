namespace ContaBancaria
{
    public class Conta
    {
        public int Id { get; set; }
        public string Titular { get; set; } = string.Empty;
        public string NumeroConta { get; set; } = string.Empty;
        public EnumTipoConta TipoConta { get; set; }
        public decimal SaldoConta { get; set; }
        public bool Ativo { get; set; }
    }

    public enum EnumTipoConta
    {
        ContaCorrente = 1,
        Poupanca = 2
    }

    public enum EnumTipoMovimentacao
    {
        Entrada = 1,
        Saida = 2
    }
}
