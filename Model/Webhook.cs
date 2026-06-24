namespace PagamentoMercadoPago.Model
{
    public class Webhook
    {
        public string? Type { get; set; }
        public MercadoPagoWebhookDataDto? Data { get; set; }
    }

    public class MercadoPagoWebhookDataDto
    {
        public string? Id { get; set; }
    }
}