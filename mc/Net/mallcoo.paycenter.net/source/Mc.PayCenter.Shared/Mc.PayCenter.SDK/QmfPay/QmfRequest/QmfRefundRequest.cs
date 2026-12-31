using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Newtonsoft.Json;

namespace Mc.PayCenter.SDK
{
    /// <summary>
    /// 全民付退款请求
    /// </summary>
    public class QmfRefundRequest: QmfRequestBase
    {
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
        /// <summary>
        /// 加载数据
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        public QmfRefundRequest(RefundOrder order, PaymentOrder paymentOrder, QmfPayAccount account) : base(account)
        {
            RefundAmount = (int)(order.RefundAmount * 100);
            //去除退款说明
            //RefundDesc = order.RefundDes;
            MerOrderId = account.MsgSrcId + order.PayOrderId;
            RefundOrderId = account.MsgSrcId + order.Id;
            TargetOrderId = paymentOrder.TransactionId;
        }
    }
}
