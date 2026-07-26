using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using GlamApp.Settings;
using Microsoft.Extensions.Options;

namespace GlamApp.Services.Payments;

public class PayPalService
{
    private readonly HttpClient _httpClient;
    private readonly PayPalSettings _settings;

    public PayPalService(HttpClient httpClient, IOptions<PayPalSettings> options)
    {
        _httpClient = httpClient;
        _settings = options.Value;
    }

    private async Task<string> GetAccessTokenAsync()
    {
        var credentials = Convert.ToBase64String(
            Encoding.UTF8.GetBytes($"{_settings.ClientId}:{_settings.ClientSecret}"));

        using var request = new HttpRequestMessage(HttpMethod.Post,
            $"{_settings.BaseUrl}/v1/oauth2/token");

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Basic", credentials);

        request.Content = new StringContent("grant_type=client_credentials",
            Encoding.UTF8, "application/x-www-form-urlencoded");

        var response = await _httpClient.SendAsync(request);
        var json = await response.Content.ReadAsStringAsync();
        var doc = JsonDocument.Parse(json);
        return doc.RootElement.GetProperty("access_token").GetString()!;
    }

    public async Task<(string OrderId, string ApprovalUrl, string RawResponse)> CreateOrderAsync(
        decimal total, string reference)
    {
        var token = await GetAccessTokenAsync();

        var body = new
        {
            intent = "CAPTURE",
            purchase_units = new[]
            {
                new
                {
                    description = reference,
                    amount = new
                    {
                        currency_code = "USD",
                        value = total.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)
                    }
                }
            },
            application_context = new
            {
                return_url = _settings.ReturnUrl,
                cancel_url = _settings.CancelUrl
            }
        };

        using var request = new HttpRequestMessage(HttpMethod.Post,
            $"{_settings.BaseUrl}/v2/checkout/orders");

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        request.Content = JsonContent.Create(body);

        var response = await _httpClient.SendAsync(request);
        var raw = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException($"PayPal error: {raw}");

        var doc = JsonDocument.Parse(raw);
        var orderId = doc.RootElement.GetProperty("id").GetString()!;
        var approvalUrl = doc.RootElement
            .GetProperty("links")
            .EnumerateArray()
            .First(l => l.GetProperty("rel").GetString() == "approve")
            .GetProperty("href")
            .GetString()!;

        return (orderId, approvalUrl, raw);
    }

    public async Task<(string CaptureId, string RawResponse)> CaptureOrderAsync(string paypalOrderId)
    {
        var token = await GetAccessTokenAsync();

        using var request = new HttpRequestMessage(HttpMethod.Post,
            $"{_settings.BaseUrl}/v2/checkout/orders/{paypalOrderId}/capture");

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        request.Content = new StringContent("{}", Encoding.UTF8, "application/json");

        var response = await _httpClient.SendAsync(request);
        var raw = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException($"PayPal capture error: {raw}");

        var doc = JsonDocument.Parse(raw);
        var captureId = doc.RootElement
            .GetProperty("purchase_units")[0]
            .GetProperty("payments")
            .GetProperty("captures")[0]
            .GetProperty("id")
            .GetString()!;

        return (captureId, raw);
    }
}
