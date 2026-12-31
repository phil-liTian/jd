using System;
using System.Collections.Generic;
using Mc.PayCenter.SDK.McNotify;
using MongoDB.Bson.Serialization.Attributes;
using Newtonsoft.Json;

namespace Mc.PayCenter.SDK.AliPay.AliResult
{
    /// <summary>
    /// 支付退款请求响应结果
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AliRefundResult:AliResponse,IRefundNotify
    {
        public AliRefundResult()
        {
            ResponseName = "alipay_trade_refund_response";
        }

        /// <summary>
        /// 商户订单号
        /// </summary>
        [HttpParam("out_trade_no")]
        [JsonProperty("out_trade_no")]
        public string OutTradeNo { get; set; }
        /// <summary>
        /// 支付宝单号
        /// </summary>
        [HttpParam("trade_no")]
        [JsonProperty("trade_no")]
        public string TradeNo { get; set; }
        /// <summary>
        /// 用户登录ID
        /// </summary>
        [HttpParam("buyer_logon_id")]
        [JsonProperty("buyer_logon_id")]
        public string BuyerLogonId { get; set; }
        /// <summary>
        /// 本次退款是否发生了资金变化
        /// </summary>
        [HttpParam("fund_change")]
        [JsonProperty("fund_change")]
        public string FundChange { get; set; }
        /// <summary>
        /// 退款金额
        /// </summary>
        [HttpParam("refund_fee")]
        [JsonProperty("refund_fee")]
        public decimal RefundFee { get; set; }
        /// <summary>
        /// 退款支付时间
        /// </summary>
        [HttpParam("gmt_refund_pay")]
        [JsonProperty("gmt_refund_pay")]
        public DateTime GmtRefundPay { get; set; }
        /// <summary>
        /// 退款使用的资金渠道
        /// </summary>
        [HttpParam("refund_detail_item_list")]
        [JsonProperty("refund_detail_item_list")]
        public List<AliFundInfo> RefundDetailItemList { get; set; }
        /// <summary>
        /// 商户门店名称
        /// </summary>
        [HttpParam("store_name")]
        [JsonProperty("store_name")]
        public string StoreName { get; set; }
        /// <summary>
        /// 购买者用户ID
        /// </summary>
        [HttpParam("buyer_user_id")]
        [JsonProperty("buyer_user_id")]
        public string BuyerUserId { get; set; }
        /// <summary>
        /// 本次商户实际退回金额
        /// </summary>
        [HttpParam("send_back_fee")]
        [JsonProperty("send_back_fee")]
        public decimal SendBackFee { get; set; }

        public RefundNotify ToNotify()
        {
            return new RefundNotify
            {
                AppId = "",
                Buyer = BuyerUserId,
                RefundAmount = RefundFee,
                RefundNo = TradeNo,
                TimeEnd = GmtRefundPay,
                TransactionId = "",
            };
        }
    }
}
