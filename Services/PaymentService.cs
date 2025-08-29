using Newtonsoft.Json;
using OishiBite.Models.PaymentModels;
using System.Text;

namespace OishiBite.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly ILogger<PaymentService> _logger;

        public PaymentService(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            ILogger<PaymentService> logger)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<bool> VerifyKhaltiPaymentAsync(string token, decimal amount)
        {
            try
            {
                var secretKey = _configuration["Khalti:SecretKey"];
                if (string.IsNullOrEmpty(secretKey))
                {
                    _logger.LogError("Khalti secret key is not configured.");
                    return false;
                }

                var payload = new KhaltiVerificationRequest
                {
                    Token = token,
                    Amount = (int)(amount * 100) // Convert to paisa
                };

                var json = JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var client = _httpClientFactory.CreateClient();
                client.DefaultRequestHeaders.Add("Authorization", $"Key {secretKey}");

                var response = await client.PostAsync("https://khalti.com/api/v2/payment/verify/", content);

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("Khalti payment verified successfully.");
                    return true;
                }

                var error = await response.Content.ReadAsStringAsync();
                _logger.LogWarning("Khalti verification failed: {0}", error);
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during Khalti payment verification.");
                return false;
            }
        }
    }
}
