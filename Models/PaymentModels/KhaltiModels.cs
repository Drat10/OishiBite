using Newtonsoft.Json;

namespace OishiBite.Models.PaymentModels
{
    public class KhaltiVerificationRequest
    {
        [JsonProperty("token")]
        public string Token { get; set; }

        [JsonProperty("amount")]
        public int Amount { get; set; }
    }

    public class KhaltiVerificationResponse
    {
        [JsonProperty("idx")]
        public string Idx { get; set; }

        [JsonProperty("token")]
        public string Token { get; set; }

        [JsonProperty("amount")]
        public int Amount { get; set; }

        [JsonProperty("refunded")]
        public bool Refunded { get; set; }

        [JsonProperty("user")]
        public KhaltiUser User { get; set; }

        [JsonProperty("state")]
        public KhaltiState State { get; set; }
    }

    public class KhaltiUser
    {
        [JsonProperty("idx")]
        public string Idx { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("mobile")]
        public string Mobile { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }
    }

    public class KhaltiState
    {
        [JsonProperty("idx")]
        public string Idx { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("template")]
        public int Template { get; set; }
    }
}