using Microsoft.AspNetCore.Mvc;
using PagamentoMercadoPago.Model;
using PagamentoMercadoPago.Service;
using PagamentoMercadoPago.Services;

namespace PagamentoMercadoPago.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PagamentosController : ControllerBase
{
    private readonly ICriarPagamento _criarPagamento;

    public PagamentosController(ICriarPagamento criarPagamento)
    {
        _criarPagamento = criarPagamento;
    }

    [HttpPost("criar-preferencia")]
    public async Task<IActionResult> CriarPreferencia([FromBody] PreferenciaRequest request)
    {
        if (request.Valor <= 0)
            return BadRequest("Valor inválido.");

        var response = await _criarPagamento.CriarPreferenciaAsync(request);

        return Ok(response);
    }

    [HttpPost("webhook")]
    public IActionResult Webhook([FromBody] Webhook webhook)
    {
        var paymentId = webhook.Data?.Id;
        var type = webhook.Type;

        Console.WriteLine($"Tipo: {type}");
        Console.WriteLine($"PaymentId: {paymentId}");

        return Ok();
    }
}