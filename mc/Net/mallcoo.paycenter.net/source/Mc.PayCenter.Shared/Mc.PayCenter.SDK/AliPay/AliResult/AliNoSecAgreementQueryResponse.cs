using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.Enum;
using Mc.PayCenter.SDK.McNotify;
using Newtonsoft.Json.Serialization;
using Newtonsoft.Json;

namespace Mc.PayCenter.SDK.AliPay.AliResult
{
    public class AliNoSecAgreementQueryResponse : AliResponse,IPayNotify
    {
        public AliNoSecAgreementQueryResponse()
        {
            ResponseName = "alipay_eco_mycar_parking_agreement_query_response";
        }

        [JsonProperty("agreement_status")]
        public string AgreementStatus { get; set; }

        [JsonProperty("advance_status")]
        public string AdvanceStatus { get; set; }

        public PaymentNotify ToPaymentNotify(int channel)
        {
            throw new NotImplementedException();
        }

        public int GetAccountVersion()
        {
            throw new NotImplementedException();
        }

        public string GetOutTradeNo()
        {
            throw new NotImplementedException();
        }

        public decimal GetAmount()
        {
            throw new NotImplementedException();
        }
    }
}
