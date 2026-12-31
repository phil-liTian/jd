using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Util;
using Newtonsoft.Json;

namespace Mc.PayCenter.SDK.JdPay.Models
{
    public class JdPayRenfundRequest : JdPayBase
    {
        /// <summary>
        /// 商户号
        /// </summary>
        [HttpParam("merchant")]
        [JsonProperty("merchant")]
        public string Merchant { get; set; }

        /// <summary>
        /// 交易流水号
        /// </summary>
        [HttpParam("tradeNum")]
        [JsonProperty("tradeNum")]
        public string TradeNum { get; set; }

        /// <summary>
        /// 原交易流水号
        /// </summary>
        [HttpParam("oTradeNum")]
        [JsonProperty("oTradeNum")]
        public string OTradeNum { get; set; }

        /// <summary>
        /// 交易金额
        /// </summary>
        [HttpParam("amount")]
        [JsonProperty("amount")]
        public string Amount { get; set; }
  
        /// <summary>
        /// 货币种类
        /// </summary>
        [HttpParam("currency")]
        [JsonProperty("currency")]
        public string Currency { get; set; }

        /// <summary>
        /// 异步通知页 面地址
        /// </summary>
        [HttpParam("notifyUrl")]
        [JsonProperty("notifyUrl")]
        public string NotifyUrl { get; set; }

        public JdPayRenfundRequest()
        {
            Currency = "CNY";
        }

        public override void InitOrder(object order, JdPayAccount account)
        {
            var refundOrder = order as RefundOrder;
            if (refundOrder == null)
                throw new Exception("订单数据异常");
            Merchant = account.MchId;
            TradeNum = refundOrder.Id;
            OTradeNum = refundOrder.PayOrderId;
            Amount = ((int)(refundOrder.RefundAmount * 100)).ToString();
            NotifyUrl = GlobalConfigContainerUtil.Instance().JdPayRefundNotifyUrl + "?orderId=" + refundOrder.Id;
        }
    }
}
