using System.Globalization;
using Mc.Gift.Entity;
using Newtonsoft.Json;

namespace Mc.Gift.ClientApp.Service.Risk
{
    public class RiskDispositionMessage
    {
        [JsonProperty("businessId")]
        public string BusinessID { get; set; }

        [JsonProperty("dispositionCategory")]
        public string DispositionCategory { get; set; }

        [JsonProperty("dispositionMethod")]
        public string DispositionMethod { get; set; }

        [JsonProperty("dispositionTime")]
        public string DispositionTime { get; set; }

        [JsonProperty("lossAmount", NullValueHandling = NullValueHandling.Ignore)]
        public decimal? LossAmount { get; set; }

        [JsonProperty("verificationResult", NullValueHandling = NullValueHandling.Ignore)]
        public string VerificationResult { get; set; }

        public static RiskDispositionMessage FromRecord(GiftRiskRecord record)
        {
            return new RiskDispositionMessage
            {
                BusinessID = record.ID,
                DispositionCategory = record.DisposalType,
                DispositionMethod = record.DisposalMethod,
                DispositionTime = record.DisposalTime.Value.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
                LossAmount = record.DisposalType == "BLOCKED" || record.VerifyResult == "FAIL" ? record.LossAmount * record.Count : (decimal? )null,
                VerificationResult = record.VerifyResult == "PASS" ? "通过" : record.VerifyResult == "FAIL" ? "无结果" : null
            };
        }
    }
}
