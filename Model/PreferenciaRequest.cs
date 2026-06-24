namespace PagamentoMercadoPago.Model
{
    public class PreferenciaRequest
    {
        public string Titulo { get; set; } = string.Empty;
        public int Quantidade { get; set; } = 1;
        public decimal Valor { get; set; }
        public string EmailPagador { get; set; } = string.Empty;
    }
}
