namespace ContaBancaria.Servicos
{
    public class Cartao
    {
        public int Id { get; set; }
        public int CodigoContaBancaria { get; set; }
        public string Numero { get; set; } = string.Empty;
        public string Titular { get; set; } = string.Empty;
        public decimal Limite { get; set; }
        public decimal LimiteDisponivel { get; set; }
        public bool Ativo { get; set; } = true;
    }
}
