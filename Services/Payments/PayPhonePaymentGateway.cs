using System.Net.Http.Headers;
using System.Net.Http.Json;
using GlamApp.Services.Interfaces;
using GlamApp.Settings;
using Microsoft.Extensions.Options;

namespace GlamApp.Services.Payments;

public class PayPhonePaymentGateway : IPaymentGateway
{
    private readonly HttpClient _httpClient;
    private readonly PayPhoneSettings _settings;

    public string ProviderName => "PayPhone";

    public PayPhonePaymentGateway(HttpClient httpClient, IOptions<PayPhoneSettings> options)
    {
        _httpClient = httpClient;
        _settings = options.Value;
    }

    public async Task<PaymentStartResult> CreatePaymentAsync(PaymentRequest request)
    {
        try
        {
            int amountInCents = (int)Math.Round(request.Amount * 100, MidpointRounding.AwayFromZero);

            var body = new
            {
                amount = amountInCents,
                amountWithoutTax = amountInCents,
                amountWithTax = 0,
                tax = 0,
                service = 0,
                tip = 0,
                currency = request.Currency,
                reference = request.Reference,
                clientTransactionId = request.ClientTransactionId,
                additionalData = request.Reference,
                oneTime = true,
                expireIn = 0,
                isAmountEditable = false
            };

            using var httpRequest = new HttpRequestMessage(HttpMethod.Post,
                "https://pay.payphonetodoesposible.com/api/Links");

            httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _settings.Token);
            httpRequest.Content = JsonContent.Create(body);

            var response = await _httpClient.SendAsync(httpRequest);
            var content = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                return new PaymentStartResult { Success = false, ErrorMessage = content, RawResponse = content };

            var link = content.Trim('"');

            return new PaymentStartResult
            {
                Success = true,
                ExternalId = request.ClientTransactionId,
                PaymentUrl = link,
                RawResponse = content
            };
        }
        catch (Exception ex)
        {
            return new PaymentStartResult { Success = false, ErrorMessage = ex.Message };
        }
    }

    public Task<PaymentVerificationResult> VerifyPaymentAsync(string transactionId)
    {
        // PayPhone API Link no expone endpoint de verificación;
        // la confirmación se realiza manualmente en el flujo del negocio.
        return Task.FromResult(new PaymentVerificationResult
        {
            Success = true,
            CaptureId = transactionId,
            RawResponse = string.Empty
        });
    }
}
