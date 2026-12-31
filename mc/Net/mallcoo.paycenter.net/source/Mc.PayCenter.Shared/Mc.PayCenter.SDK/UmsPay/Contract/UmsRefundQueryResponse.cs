using System;
using System.Globalization;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.SDK.McNotify;
using Newtonsoft.Json;

namespace Mc.PayCenter.SDK.UmsPay.Contract
{
    /// <summary>
    /// 银联商务查询退款参数
    /// </summary>
    public class UmsRefundQueryRequest : UmsRequestBase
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


        public UmsRefundQueryRequest(RefundOrder order, UmsWxPayAccount account) : base(account)
        {
            MerOrderId = account.MsgSrcId + order.Id;
            InstMid = account.InstMid;
            MsgType = "refundQuery";
        }
    }

    public class UmsRefundQueryResponse : UmsResponseBase, IRefundNotify
    {
        /// <summary>
        ///退款状态
        /// </summary>
        [HttpParam("refundStatus")]
        [JsonProperty("refundStatus")]
        public string RefundStatus { get; set; }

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
        ///平台流水号，类似检索参考号
        /// </summary>
        [HttpParam("seqId")]
        [JsonProperty("seqId")]
        public string SeqId { get; set; }
        /// <summary>
        ///清分ID，如果来源方传了bankRefId就等于bankRefId，否则等于seqId
        /// </summary>
        [HttpParam("settleRefId")]
        [JsonProperty("settleRefId")]
        public string SettleRefId { get; set; }
        /// <summary>
        ///交易状态 
        /// NEW_ORDER 	新订单	 
        ///UNKNOWN 不明确的交易状态
        ///TRADE_CLOSED 在指定时间段内未支付时关闭的交易；在交易完成全额退款成功时关闭的交易；支付失败的交易。	TRADE_CLOSED的交易不允许进行任何操作。
        ///WAIT_BUYER_PAY 交易创建，等待买家付款。	 
        ///TRADE_SUCCESS 支付成功
        ///TRADE_REFUND 订单转入退货流程    退货可能是部分也可能是全部。
        /// </summary>
        [HttpParam("status")]
        [JsonProperty("status")]
        public string Status { get; set; }
        /// <summary>
        ///支付总金额,退款金额
        /// </summary>
        [HttpParam("totalAmount")]
        [JsonProperty("totalAmount")]
        public int TotalAmount { get; set; }
        /// <summary>
        ///商户名称
        /// </summary>
        [HttpParam("merName")]
        [JsonProperty("merName")]
        public string MerName { get; set; }
        /// <summary>
        ///商户订单号
        /// </summary>
        [HttpParam("merOrderId")]
        [JsonProperty("merOrderId")]
        public string MerOrderId { get; set; }
        /// <summary>
        ///第三方订单号
        /// </summary>
        [HttpParam("targetOrderId")]
        [JsonProperty("targetOrderId")]
        public string TargetOrderId { get; set; }
        /// <summary>
        ///目标平台代码
        /// </summary>
        [HttpParam("targetSys")]
        [JsonProperty("targetSys")]
        public string TargetSys { get; set; }
        /// <summary>
        ///目标平台的状态
        /// </summary>
        [HttpParam("targetStatus")]
        [JsonProperty("targetStatus")]
        public string TargetStatus { get; set; }

        /// <summary>
        ///支付渠道商户号，各渠道情况不同，酌情转换
        /// </summary>
        [HttpParam("targetMid")]
        [JsonProperty("targetMid")]
        public string TargetMid { get; set; }
        /// <summary>
        ///银行卡号，如果有的话
        /// </summary>
        [HttpParam("bankCardNo")]
        [JsonProperty("bankCardNo")]
        public string BankCardNo { get; set; }
        /// <summary>
        ///银行信息
        /// </summary>
        [HttpParam("bankInfo")]
        [JsonProperty("bankInfo")]
        public string BankInfo { get; set; }
        /// <summary>
        ///支付渠道列表 示例：支付宝余额:33|优惠券:55
        /// </summary>
        [HttpParam("refundFunds")]
        [JsonProperty("refundFunds")]
        public string RefundFunds { get; set; }
        /// <summary>
        ///支付渠道描述
        /// </summary>
        [HttpParam("refundFundsDesc")]
        [JsonProperty("refundFundsDesc")]
        public string RefundFundsDesc { get; set; }

        /// <summary>
        ///支付时间，格式yyyy-MM-dd HH:mm:ss
        /// </summary>
        [HttpParam("payTime")]
        [JsonProperty("payTime")]
        public DateTime PayTime { get; set; }

        /// <summary>
        ///结算日期，格式yyyy-MM-dd支付订单号
        /// </summary>
        [HttpParam("settleDate")]
        [JsonProperty("settleDate")]
        public DateTime SettleDate { get; set; }

        /// <summary>
        ///商户实退金额
        /// </summary>
        [HttpParam("sendBackAmount")]
        [JsonProperty("sendBackAmount")]
        public string SendBackAmount { get; set; }

        public RefundNotify ToNotify()
        {
            var notify = new RefundNotify
            {
                AppId =  Mid,
                RefundAmount = TotalAmount,
                RefundNo = RefundOrderId,
                TransactionId = SeqId,
                TimeEnd = PayTime
            };
            return notify;
        }
    }
}
