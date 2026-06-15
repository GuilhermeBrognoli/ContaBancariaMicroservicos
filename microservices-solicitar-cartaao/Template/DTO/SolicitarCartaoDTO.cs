namespace ContaBancaria.DTO
{
    public class SolicitarCartaoDTO
    { 
        public int CodigoContaBancaria { get; set; }
        public string Titular { get; set; } = string.Empty;
        public decimal Limite { get; set; }
    }
}
