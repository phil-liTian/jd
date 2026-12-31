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
    public class AliNoSecResponse:AliResponse,IPayNotify
    {
        public AliNoSecResponse()
        {
            ResponseName = "alipay_eco_mycar_parking_order_pay_response";
        }

        [JsonProperty("trade_no")]
        public string TradeNo { get; set; }
        [JsonProperty("user_id")]
        public string UserId { get; set; }
        [JsonProperty("out_trade_no")]
        public string OutTradeNo { get; set; }
        [JsonProperty("total_fee")]
        public decimal TotalFee { get; set; }
        [JsonProperty("gmt_payment")]
        public DateTime GmtPayment { get; set; }

        public PaymentNotify ToPaymentNotify(int channel)
        {
            return new PaymentNotify
            {
                TimeEnd = GmtPayment,
                AccountVersion = 0,
                Buyer = UserId,
                Channel = channel,
                OutTradeNo = OutTradeNo,
                SellerId = UserId,
                TradeState = "1",
                TransactionId = TradeNo,
            };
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
