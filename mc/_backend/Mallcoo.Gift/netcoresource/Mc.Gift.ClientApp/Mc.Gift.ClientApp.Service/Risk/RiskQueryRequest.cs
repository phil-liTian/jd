using Newtonsoft.Json;

namespace Mc.Gift.ClientApp.Service.Risk
{
    public class RiskQueryRequest
    {
        [JsonProperty("projectId")]
        public string ProjectID { get; set; }

        [JsonProperty("userId")]
        public string UserID { get; set; }

        [JsonProperty("phone")]
        public string Phone { get; set; }

        [JsonProperty("businessId")]
        public string BusinessID { get; set; }

        [JsonProperty("businessType")]
        public string BusinessType { get; set; } = "GIFT";

        [JsonProperty("businessScene")]
        public string BusinessScene { get; set; } = "ORDER_SUBMIT_FOR_USER";

        [JsonProperty("securityLevel")]
        public string SecurityLevel { get; set; } = "LOW";

        [JsonProperty("eventTime")]
        public string EventTime { get; set; }

        [JsonProperty("orderId")]
        public string OrderID { get; set; }

        [JsonProperty("orderTime")]
        public string OrderTime { get; set; }

        [JsonProperty("merchandiseInfo")]
        public string MerchandiseInfo { get; set; }

        [JsonProperty("orderAmount")]
        public long OrderAmount { get; set; }

        [JsonProperty("orderCurrency")]
        public string OrderCurrency { get; set; } = "CNY";

        [JsonProperty("blackBox")]
        public string BlackBox { get; set; }

        [JsonProperty("behavior_token", NullValueHandling = NullValueHandling.Ignore)]
        public string BehaviorToken { get; set; }

        [JsonProperty("ip", NullValueHandling = NullValueHandling.Ignore)]
        public string IP { get; set; }
    }
}
