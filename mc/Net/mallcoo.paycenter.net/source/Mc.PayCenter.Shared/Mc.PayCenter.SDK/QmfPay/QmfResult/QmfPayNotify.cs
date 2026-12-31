using Mc.PayCenter.Enum;
using Mc.PayCenter.SDK.McNotify;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK
{
    /// <summary>
    /// 银联商务全民付结果通知
    /// </summary>
    public class QmfPayNotify : IPayNotify, IRefundNotify
    {
        /// <summary>
        ///商户号
        /// </summary>
        [HttpParam("mid")]
        [JsonProperty("mid")]
        public string Mid { get; set; }
        /// <summary>
        ///终端号
        /// </summary>
        [HttpParam("tid")]
        [JsonProperty("tid")]
        public string Tid { get; set; }
        /// <summary>
        ///业务类型
        /// </summary>
        [HttpParam("instMid")]
        [JsonProperty("instMid")]
        public string InstMid { get; set; }
        /// <summary>
        ///附加数据
        /// </summary>
        [HttpParam("attachedData")]
        [JsonProperty("attachedData")]
        public string AttachedData { get; set; }
        /// <summary>
        ///支付银行信息
        /// </summary>
        [HttpParam("bankCardNo")]
        [JsonProperty("bankCardNo")]
        public string BankCardNo { get; set; }
        /// <summary>
        ///资金渠道
        /// </summary>
        [HttpParam("billFunds")]
        [JsonProperty("billFunds")]
        public string BillFunds { get; set; }
        /// <summary>
        ///资金渠道说明
        /// </summary>
        [HttpParam("billFundsDesc")]
        [JsonProperty("billFundsDesc")]
        public string BillFundsDesc { get; set; }
        /// <summary>
        ///卖家ID
        /// </summary>
        [HttpParam("buyerId")]
        [JsonProperty("buyerId")]
        public string BuyerId { get; set; }
        /// <summary>
        ///买家用户名
        /// </summary>
        [HttpParam("buyerUsername")]
        [JsonProperty("buyerUsername")]
        public string BuyerUserName { get; set; }

        /// <summary>
        ///实付金额
        /// </summary>
        [HttpParam("buyerPayAmount")]
        [JsonProperty("buyerPayAmount")]
        public int BuyerPayAmount { get; set; }
        /// <summary>
        ///订单金额，单位分
        /// </summary>
        [HttpParam("totalAmount")]
        [JsonProperty("totalAmount")]
        public int TotalAmount { get; set; }
        /// <summary>
        ///开票金额
        /// </summary>
        [HttpParam("invoiceAmount")]
        [JsonProperty("invoiceAmount")]
        public int InvoiceAmount { get; set; }
        /// <summary>
        ///商户订单号
        /// </summary>
        [HttpParam("merOrderId")]
        [JsonProperty("merOrderId")]
        public string MerOrderId { get; set; }
        /// <summary>
        ///支付时间，格式yyyy-MM-dd HH:mm:ss
        /// </summary>
        [HttpParam("payTime")]
        [JsonProperty("payTime")]
        public DateTime PayTime { get; set; }
        /// <summary>
        ///实收金额
        /// </summary>
        [HttpParam("receiptAmount")]
        [JsonProperty("receiptAmount")]
        public int ReceiptAmount { get; set; }
        /// <summary>
        ///支付银行卡参考号
        /// </summary>
        [HttpParam("refId")]
        [JsonProperty("refId")]
        public string RefId { get; set; }
        /// <summary>
        ///退款金额
        /// </summary>
        [HttpParam("refundAmount")]
        [JsonProperty("refundAmount")]
        public int RefundAmount { get; set; }
        /// <summary>
        ///退款说明
        /// </summary>
        [HttpParam("refundDesc")]
        [JsonProperty("refundDesc")]
        public string RefundDesc { get; set; }
        /// <summary>
        ///系统交易流水号
        /// </summary>
        [HttpParam("seqId")]
        [JsonProperty("seqId")]
        public string SeqId { get; set; }
        /// <summary>
        ///结算日期，格式yyyy-MM-dd
        /// </summary>
        [HttpParam("settleDate")]
        [JsonProperty("settleDate")]
        public DateTime SettleDate { get; set; }
        /// <summary>
        ///订单状态
        /// </summary>
        [HttpParam("status")]
        [JsonProperty("status")]
        public string Status { get; set; }
        /// <summary>
        ///卖家子ID
        /// </summary>
        [HttpParam("subBuyerId")]
        [JsonProperty("subBuyerId")]
        public string SubBuyerId { get; set; }
        /// <summary>
        ///渠道订单号
        /// </summary>
        [HttpParam("targetOrderId")]
        [JsonProperty("targetOrderId")]
        public string TargetOrderId { get; set; }
        /// <summary>
        ///支付渠道
        /// </summary>
        [HttpParam("targetSys")]
        [JsonProperty("targetSys")]
        public string TargetSys { get; set; }

        /// <summary>
        ///签名
        /// </summary>
        [HttpParam("sign")]
        [JsonProperty("sign")]
        public string Sign { get; set; }

        /// <summary>
        ///商户出资优惠金额
        /// </summary>
        [HttpParam("couponMerchantContribute")]
        [JsonProperty("couponMerchantContribute")]
        public int CouponMerchantContribute { get; set; }

        /// <summary>
        ///其他出资优惠金额
        /// </summary>
        [HttpParam("couponOtherContribute")]
        [JsonProperty("couponOtherContribute")]
        public int CouponOtherContribute { get; set; }

        /// <summary>
        ///微信活动ID
        /// </summary>
        [HttpParam("activityIds")]
        [JsonProperty("activityIds")]
        public string ActivityIds { get; set; }


        /// <summary>
        ///退货渠道订单号
        /// </summary>
        [HttpParam("refundTargetOrderId")]
        [JsonProperty("refundTargetOrderId")]
        public string RefundTargetOrderId { get; set; }

        /// <summary>
        ///退货时间
        /// </summary>
        [HttpParam("refundPayTime")]
        [JsonProperty("refundPayTime")]
        public DateTime RefundPayTime { get; set; }
        /// <summary>
        ///结算日期
        /// </summary>
        [HttpParam("refundSettleDate")]
        [JsonProperty("refundSettleDate")]
        public string RefundSettleDate { get; set; }
        /// <summary>
        ///订单详情
        /// </summary>
        [HttpParam("orderDesc")]
        [JsonProperty("orderDesc")]
        public string OrderDesc { get; set; }
        /// <summary>
        ///订单创建时间
        /// </summary>
        [HttpParam("createTime")]
        [JsonProperty("createTime")]
        public DateTime CreateTime { get; set; }
        /// <summary>
        ///商户UUID
        /// </summary>
        [HttpParam("mchntUuid")]
        [JsonProperty("mchntUuid")]
        public string MchntUuid { get; set; }
        /// <summary>
        ///转接系统
        /// </summary>
        [HttpParam("connectSys")]
        [JsonProperty("connectSys")]
        public string ConnectSys { get; set; }
        /// <summary>
        ///商户所属分支机构代码
        /// </summary>
        [HttpParam("subInst")]
        [JsonProperty("subInst")]
        public string SubInst { get; set; }
        /// <summary>
        ///营销联盟优惠金额
        /// </summary>
        [HttpParam("yxlmAmount")]
        [JsonProperty("yxlmAmount")]
        public int YxlmAmount { get; set; }
        /// <summary>
        ///退货外部订单号
        /// </summary>
        [HttpParam("refundExtOrderId")]
        [JsonProperty("refundExtOrderId")]
        public string RefundExtOrderId { get; set; }
        /// <summary>
        ///商品交易单号
        /// </summary>
        [HttpParam("goodsTradeNo")]
        [JsonProperty("goodsTradeNo")]
        public string GoodsTradeNo { get; set; }
        /// <summary>
        ///外部订单号
        /// </summary>
        [HttpParam("extOrderId")]
        [JsonProperty("extOrderId")]
        public string ExtOrderId { get; set; }
        /// <summary>
        ///担保交易状态
        /// </summary>
        [HttpParam("secureStatus")]
        [JsonProperty("secureStatus")]
        public string SecureStatus { get; set; }
        /// <summary>
        ///担保完成金额
        /// </summary>
        [HttpParam("completeAmount")]
        [JsonProperty("completeAmount")]
        public string CompleteAmount { get; set; }
        /// <summary>
        ///退货订单号
        /// </summary>
        [HttpParam("refundOrderId")]
        [JsonProperty("refundOrderId")]
        public string RefundOrderId { get; set; }
       

        public PaymentNotify ToPaymentNotify(int channel)
        {
            return new PaymentNotify
            {
                AccountVersion = GetAccountVersion(),
                Buyer = BuyerId,
                Channel = channel,
                OutTradeNo = GetOutTradeNo(),
                SellerId = Mid,
                TimeEnd = PayTime,
                TransactionId = TargetOrderId,
                TradeState = Status,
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
            return MerOrderId?.Substring(4, MerOrderId.Length - 4); ;
        }

        public decimal GetAmount()
        {
            return TotalAmount / 100.00m;
        }

        public RefundNotify ToNotify()
        {
            return new RefundNotify
            {
                AppId = Mid,
                Buyer = BuyerId,
                RefundAmount = RefundAmount,
                RefundNo = TargetOrderId,
                TimeEnd = PayTime,
                TransactionId = TargetOrderId,
            };
        }
    }
}
