using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Util;
using Newtonsoft.Json;

namespace Mc.PayCenter.SDK.JdNoSecPay
{
    public class JdNoSecRefundData: IJdRequestData
    {
        /// <summary>
        /// 二级商户号
        /// </summary>
        [HttpParam("merchantNo")]
        [JsonProperty("merchantNo")]
        public string MerchantNo { get; set; }
        /// <summary>
        /// 商户订单号
        /// </summary>
        [HttpParam("outTradeNo")]
        [JsonProperty("outTradeNo")]
        public string OutTradeNo { get; set; }
        /// <summary>
        /// 原商户订单号
        /// </summary>
        [HttpParam("originalOutTradeNo")]
        [JsonProperty("originalOutTradeNo")]
        public string OriginalOutTradeNo { get; set; }
        /// <summary>
        /// 交易金额
        /// </summary>
        [HttpParam("tradeAmount")]
        [JsonProperty("tradeAmount")]
        public string TradeAmount { get; set; }

        /// <summary>
        /// 交易描述
        /// </summary>
        [HttpParam("tradeSubject")]
        [JsonProperty("tradeSubject")]
        public string TradeSubject { get; set; }

        /// <summary>
        /// 异步通知地址
        /// </summary>
        [HttpParam("notifyUrl")]
        [JsonProperty("notifyUrl")]
        public string NotifyUrl { get; set; }

        ///// <summary>
        ///// 回传参数
        ///// </summary>
        //[HttpParam("returnParams")]
        //[JsonProperty("returnParams")]
        //public string ReturnParams { get; set; }
        ///// <summary>
        ///// 分账信息
        ///// </summary>
        //[HttpParam("divisionAccountTradeInfoList")]
        //[JsonProperty("divisionAccountTradeInfoList")]
        //public string DivisionAccountTradeInfoList { get; set; }

        //public JdNoSecRefundData(RefundOrder order, JdNoSecPayAccount account)
        //{
        //    OutTradeNo = order.Id;
        //    TradeAmount = ((int)(order.OrderAmount * 100)).ToString();
        //    NotifyUrl = ConfigContainer.JdNoSecPayNoticeUrl;
        //    MerchantNo = account.MerId;
        //    TradeSubject = order.RefundDes;
        //    OriginalOutTradeNo = order.OrderNo;
        //}


        public void AssembleData<TOrder>(JdNoSecPayAccount account, TOrder _order)
        {
            RefundOrder order = _order as RefundOrder;
            OutTradeNo = order.Id;
            TradeAmount = ((int)(order.OrderAmount * 100)).ToString();
            NotifyUrl = GlobalConfigContainerUtil.Instance().JdNoSecPayNoticeUrl;
            MerchantNo = account.MchId;
            TradeSubject = order.RefundDes;
            OriginalOutTradeNo = order.PayOrderId;
        }
    }
}
