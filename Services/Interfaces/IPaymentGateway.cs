namespace GlamApp.Services.Interfaces;

public interface IPaymentGateway
{
    string ProviderName { get; }
    Task<PaymentStartResult> CreatePaymentAsync(PaymentRequest request);
    Task<PaymentVerificationResult> VerifyPaymentAsync(string transactionId);
}

public class PaymentRequest
{
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "USD";
    public string Reference { get; set; } = string.Empty;
    public int VentaId { get; set; }
    public string ClientTransactionId { get; set; } = string.Empty;
}

public class PaymentStartResult
{
    public bool Success { get; set; }
    public string ExternalId { get; set; } = string.Empty;
    public string PaymentUrl { get; set; } = string.Empty;
    public string RawResponse { get; set; } = string.Empty;
    public string? ErrorMessage { get; set; }
}

public class PaymentVerificationResult
{
    public bool Success { get; set; }
    public string CaptureId { get; set; } = string.Empty;
    public string RawResponse { get; set; } = string.Empty;
    public string? ErrorMessage { get; set; }
}
