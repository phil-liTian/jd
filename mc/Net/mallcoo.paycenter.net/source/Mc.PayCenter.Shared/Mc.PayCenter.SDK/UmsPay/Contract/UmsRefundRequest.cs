using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Newtonsoft.Json;

namespace Mc.PayCenter.SDK.UmsPay.Contract
{
    /// <summary>
    /// 订单退款请求参数
    /// </summary>
    public class UmsRefundRequest:UmsRequestBase
    {
        /// <summary>
        ///业务类型
        /// </summary>
        [HttpParam("instMid")]
        [JsonProperty("instMid")]
         public string InstMid { get; set; }
        /// <summary>
        ///商户订单号
        /// </summary>
        [HttpParam("merOrderId")]
        [JsonProperty("merOrderId")]
        public string MerOrderId { get; set; }
        /// <summary>
        ///支付订单号
        /// </summary>
        [HttpParam("targetOrderId")]
        [JsonProperty("targetOrderId")]
         public string TargetOrderId { get; set; }
        /// <summary>
        ///要退货的金额
        /// </summary>
        [HttpParam("refundAmount")]
        [JsonProperty("refundAmount")]
         public int RefundAmount { get; set; }
        /// <summary>
        ///退货说明
        /// </summary>
        [HttpParam("refundDesc")]
        [JsonProperty("refundDesc")]
         public string RefundDesc { get; set; }
        /// <summary>
        ///退货交易的订单号，如不指定，则系统自动生成。
        /// </summary>
        [HttpParam("refundOrderId")]
        [JsonProperty("refundOrderId")]
        public string RefundOrderId { get; set; }

        public UmsRefundRequest(RefundOrder order,UmsWxPayAccount account) : base(account)
        {
            MsgType = "refund";
            InstMid = account.InstMid;
            RefundAmount = (int)(order.RefundAmount * 100);
            RefundDesc = order.RefundDes;
            MerOrderId = account.MsgSrcId + order.PayOrderId;
            //银联商户订单号最长长度为32,退款订单号改为支付中心退款ID
            //RefundOrderId = account.MsgSrcId + order.RefundNo;
            RefundOrderId = account.MsgSrcId + order.Id;     
        }
    }
    /// <summary>
    /// 退款请求响应参数
    /// </summary>
    public class UmsRefundResponse : UmsResponseBase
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

    }
}
