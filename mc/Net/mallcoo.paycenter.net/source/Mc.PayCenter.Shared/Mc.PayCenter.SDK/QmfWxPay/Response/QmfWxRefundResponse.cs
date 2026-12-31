using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK
{
    /// <summary>
    /// 全民付微信公众号支付订单退款返回参数
    /// </summary>
    public class QmfWxRefundResponse : QmfWxResponseBase
    {
        /// <summary>
        ///商户订单号
        /// </summary>
        [HttpParam("merOrderId")]
        [JsonProperty("merOrderId")]
        public string MerOrderId { get; set; }
        /// <summary>
        ///商户名称
        /// </summary>
        [HttpParam("merName")]
        [JsonProperty("merName")]
        public string MerName { get; set; }
        /// <summary>
        ///平台流水号
        /// </summary>
        [HttpParam("seqId")]
        [JsonProperty("seqId")]
        public string SeqId { get; set; }
        /// <summary>
        ///交易状态。
        /// </summary>
        [HttpParam("status")]
        [JsonProperty("status")]
        public string Status { get; set; }
        /// <summary>
        ///支付渠道商户号
        /// </summary>
        [HttpParam("targetMid")]
        [JsonProperty("targetMid")]
        public string TargetMid { get; set; }
        /// <summary>
        ///第三方订单号，退货交易时不返回
        /// </summary>
        [HttpParam("targetOrderId")]
        [JsonProperty("targetOrderId")]
        public string TargetOrderId { get; set; }
        /// <summary>
        ///目标平台的状态
        /// </summary>
        [HttpParam("targetStatus")]
        [JsonProperty("targetStatus")]
        public string TargetStatus { get; set; }
        /// <summary>
        ///目标平台代码
        /// </summary>
        [HttpParam("targetSys")]
        [JsonProperty("targetSys")]
        public string TargetSys { get; set; }
        /// <summary>
        ///支付总金额
        /// </summary>
        [HttpParam("totalAmount")]
        [JsonProperty("totalAmount")]
        public string TotalAmount { get; set; }
        /// <summary>
        ///总退款金额
        /// </summary>
        [HttpParam("refundAmount")]
        [JsonProperty("refundAmount")]
        public int RefundAmount { get; set; }
        /// <summary>
        ///退款渠道列表
        /// </summary>
        [HttpParam("refundFunds")]
        [JsonProperty("refundFunds")]
        public string RefundFunds { get; set; }
        /// <summary>
        ///退款渠道描述
        /// </summary>
        [HttpParam("refundFundsDesc")]
        [JsonProperty("refundFundsDesc")]
        public string RefundFundsDesc { get; set; }
        /// <summary>
        ///实付部分退款金额
        /// </summary>
        [HttpParam("refundInvoiceAmount")]
        [JsonProperty("refundInvoiceAmount")]
        public int RefundInvoiceAmount { get; set; }
        /// <summary>
        ///退货订单号
        /// </summary>
        [HttpParam("refundOrderId")]
        [JsonProperty("refundOrderId")]
        public string RefundOrderId { get; set; }
        /// <summary>
        ///目标系统退货订单号
        /// </summary>
        [HttpParam("refundTargetOrderId")]
        [JsonProperty("refundTargetOrderId")]
        public string RefundTargetOrderId { get; set; }

        /// <summary>
        ///退款状态
        /// </summary>
        [HttpParam("refundStatus")]
        [JsonProperty("refundStatus")]
        public string RefundStatus { get; set; }
        /// <summary>
        ///营销联盟优惠金额
        /// </summary>
        [HttpParam("yxlmAmount")]
        [JsonProperty("yxlmAmount")]
        public string YxlmAmount { get; set; }
    }
}
