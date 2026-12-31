using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.SDK.McNotify;
using Newtonsoft.Json;

namespace Mc.PayCenter.SDK.UmsPay.Contract
{
    /// <summary>
    /// 银联商务查询订单参数
    /// </summary>
    public class UmsQueryRequest : UmsRequestBase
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

        public UmsQueryRequest(PaymentOrder order,UmsWxPayAccount account) : base(account)
        {
            MerOrderId = account.MsgSrcId+order.Id;
            InstMid = account.InstMid;
            MsgType = "query";
        }
    }
    /// <summary>
    /// 银联商务查询订单响应
    /// </summary>
    public class UmsQueryResponse : UmsResponseBase,IPayNotify
    {
        /// <summary>
        ///附加数据
        /// </summary>
        [HttpParam("attachedData")]
        [JsonProperty("attachedData")]
        public string AttachedData { get; set; }
        /// <summary>
        ///平台流水号，类似检索参考号
        /// </summary>
        [HttpParam("seqId")]
        [JsonProperty("seqId")]
        public string SeqId { get; set; }
        /// <summary>
        ///清分ID，如果来源方传了bankRefId就等于bankRefId，否则等于seqId
        /// </summary>
        [HttpParam("refId")]
        [JsonProperty("refId")]
        public string RefId { get; set; }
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
        ///支付总金额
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
        ///买家ID
        /// </summary>
        [HttpParam("buyerId")]
        [JsonProperty("buyerId")]
        public string BuyerId { get; set; }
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
        [HttpParam("billFunds")]
        [JsonProperty("billFunds")]
        public string BillFunds { get; set; }
        /// <summary>
        ///支付渠道描述
        /// </summary>
        [HttpParam("billFundsDesc")]
        [JsonProperty("billFundsDesc")]
        public string BillFundsDesc { get; set; }
        /// <summary>
        ///买家付款的金额，支付宝会有
        /// </summary>
        [HttpParam("buyerPayAmount")]
        [JsonProperty("buyerPayAmount")]
        public int BuyerPayAmount { get; set; }
        /// <summary>
        ///买家用户名
        /// </summary>
        [HttpParam("buyerUsername")]
        [JsonProperty("buyerUsername")]
        public string BuyerUserName { get; set; }
        /// <summary>
        ///网付计算的优惠金额
        /// </summary>
        [HttpParam("couponAmount")]
        [JsonProperty("couponAmount")]
        public int CouponAmount { get; set; }
        /// <summary>
        ///交易中可给用户开具发票的金额
        /// </summary>
        [HttpParam("invoiceAmount")]
        [JsonProperty("invoiceAmount")]
        public int InvoiceAmount { get; set; }
        /// <summary>
        ///支付时间，格式yyyy-MM-dd HH:mm:ss
        /// </summary>
        [HttpParam("payTime")]
        [JsonProperty("payTime")]
        public DateTime PayTime { get; set; }
        /// <summary>
        ///商户实收金额，支付宝会有
        /// </summary>
        [HttpParam("receiptAmount")]
        [JsonProperty("receiptAmount")]
        public int ReceiptAmount { get; set; }
        /// <summary>
        ///结算日期，格式yyyy-MM-dd支付订单号
        /// </summary>
        [HttpParam("settleDate")]
        [JsonProperty("settleDate")]
        public DateTime SettleDate { get; set; }
        /// <summary>
        ///子买家ID，比如微信的subOpenId
        /// </summary>
        [HttpParam("subBuyerId")]
        [JsonProperty("subBuyerId")]
        public string SubBuyerId { get; set; }

        public PaymentNotify ToPaymentNotify(int channel)
        {
            return new PaymentNotify
            {
                Buyer = BuyerUserName,
                Channel = channel,
                AccountVersion = GetAccountVersion(),
                OutTradeNo = GetOutTradeNo(),
                SellerId = Mid,
                TimeEnd = PayTime,
                TradeState = Status,
                TransactionId = TargetOrderId,
            };
        }

        public int GetAccountVersion()
        {
            var version = 0;
            if (int.TryParse(AttachedData, out version))
                return version;
            return version;
        }

        public string GetOutTradeNo()
        {
            return MerOrderId?.Substring(4,MerOrderId.Length-4);
        }

        public decimal GetAmount()
        {
            return TotalAmount;
        }
    }
}

