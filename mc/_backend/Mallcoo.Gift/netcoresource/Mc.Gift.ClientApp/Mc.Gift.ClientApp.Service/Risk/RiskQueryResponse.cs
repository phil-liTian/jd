using Newtonsoft.Json;

namespace Mc.Gift.ClientApp.Service.Risk
{
    public class RiskQueryResponse
    {
        [JsonProperty("bizCode")]
        public int BizCode { get; set; }

        [JsonProperty("bizMsg")]
        public string BizMsg { get; set; }

        [JsonProperty("data")]
        public RiskQueryData Data { get; set; }
    }

    public class RiskQueryData
    {
        [JsonProperty("businessId")]
        public string BusinessID { get; set; }

        [JsonProperty("queryId")]
        public string QueryID { get; set; }

        [JsonProperty("riskLevel")]
        public int RiskLevel { get; set; }
    }
}
