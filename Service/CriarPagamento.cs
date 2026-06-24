using MercadoPago.Client.Preference;
using MercadoPago.Config;
using MercadoPago.Resource.Preference;
using PagamentoMercadoPago.Model;
using PagamentoMercadoPago.Service;

namespace PagamentoMercadoPago.Services;

public class CriarPagamento : ICriarPagamento
{
    private readonly IConfiguration _configuration;

    public CriarPagamento(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task<PreferenciaResponse> CriarPreferenciaAsync(PreferenciaRequest request)
    {
        MercadoPagoConfig.AccessToken =
            _configuration["MercadoPago:AccessToken"];

        var preferenceRequest = new PreferenceRequest
        {
            Items = new List<PreferenceItemRequest>
            {
                new PreferenceItemRequest
                {
                    Title = request.Titulo,
                    Quantity = request.Quantidade,
                    CurrencyId = "BRL",
                    UnitPrice = request.Valor
                }
            },

            Payer = new PreferencePayerRequest
            {
                Email = request.EmailPagador
            },

            BackUrls = new PreferenceBackUrlsRequest
            {
                Success = "https://fiscpdf.com.br/pagamento/sucesso",
                Failure = "https://fiscpdf.com.br/pagamento/falha",
                Pending = "https://fiscpdf.com.br/pagamento/pendente"
            },

            AutoReturn = "approved",

            NotificationUrl = "https://payments.fiscpdf.com.br/api/pagamentos/webhook"
        };

        var client = new PreferenceClient();
        Preference preference = await client.CreateAsync(preferenceRequest);

        return new PreferenciaResponse
        {
            PreferenceId = preference.Id,
            CheckoutUrl = preference.InitPoint,
            SandboxCheckoutUrl = preference.SandboxInitPoint
        };
    }
}