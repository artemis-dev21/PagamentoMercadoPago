using PagamentoMercadoPago.Model;

namespace PagamentoMercadoPago.Service
{
    public interface ICriarPagamento
    {
        Task<PreferenciaResponse> CriarPreferenciaAsync(PreferenciaRequest request);
    }
}
