using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WftPay.WeiXin.Response
{
    /// <summary>
    /// 退款响应
    /// </summary>
    public class RefundResponse : ResponseBase
    {
        /// <summary>
        /// 平台交易号
        /// </summary>
        [HttpParam("transaction_id")]
        public string TransactionId { get; set; }

        /// <summary>
        /// 商户系统内部的订单号
        /// </summary>
        [HttpParam("out_trade_no")]
        public string OutTradeNo { get; set; }

        /// <summary>
        /// 商户退款单号
        /// </summary>
        [HttpParam("out_refund_no")]
        public string OutRefundNo { get; set; }

        /// <summary>
        /// 平台退款单号
        /// </summary>
        [HttpParam("refund_id")]
        public string RefundId { get; set; }

        /// <summary>
        /// ORIGINAL—原路退款，默认
        /// </summary>
        [HttpParam("refund_channel")]
        public string RefundChannel { get; set; }

        /// <summary>
        /// 退款总金额,单位为分,可以做部分退款
        /// </summary>
        [HttpParam("refund_fee")]
        public int RefundFee { get; set; }

        /// <summary>
        /// 现金券退款金额 小于等于 退款金额， 退款金额-现金券退款金额为现金
        /// </summary>
        [HttpParam("coupon_refund_fee")]
        public int CouponRefundFee { get; set; }
    }
}
