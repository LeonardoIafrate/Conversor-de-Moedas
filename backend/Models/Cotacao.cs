namespace ConversorDeMoedas.Api.Models
{
    public class Cotacao
    {
        public int Id { get; set; }
        public string MoedaOrigem { get; set; } = string.Empty;
        public string MoedaDestino { get; set; } = string.Empty;
        public decimal Valor { get; set; }
        public DateTime DataConsulta { get; set; } = DateTime.UtcNow;
    }
}