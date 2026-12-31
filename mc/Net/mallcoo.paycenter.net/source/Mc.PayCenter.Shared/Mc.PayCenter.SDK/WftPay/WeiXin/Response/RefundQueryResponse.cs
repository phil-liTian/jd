using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.SDK.McNotify;

namespace Mc.PayCenter.SDK.WftPay.WeiXin.Response
{
    /// <summary>
    /// 退款查询响应
    /// </summary>
    public class RefundQueryResponse : ResponseBase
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
        /// 退款记录数
        /// </summary>
        [HttpParam("refund_count")]
        public int RefundCount { get; set; }

        /// <summary>
        /// 商户退款单号
        /// </summary>
        [HttpParam("out_refund_no_0")]
        public string OutRefundNos { get; set; }

        /// <summary>
        /// 平台退款单号
        /// </summary>
        [HttpParam("refund_id_0")]
        public string RefundId { get; set; }

        /// <summary>
        /// ORIGINAL—原路退款，默认
        /// </summary>
        [HttpParam("refund_channel_0")]
        public string RefundChannel { get; set; }

        /// <summary>
        /// 退款总金额,单位为分,可以做部分退款
        /// </summary>
        [HttpParam("refund_fee_0")]
        public int RefundFee { get; set; }
        /// <summary>
        /// 现金券退款金额 小于等于 退款金额， 退款金额-现金券退款金额为现金
        /// </summary>
        [HttpParam("coupon_refund_fee_0")]
        public int CouponRefundFee { get; set; }

        /// <summary>
        /// 退款时间 yyyyMMddHHmmss
        /// </summary>
        [HttpParam("refund_time_0")]
        public DateTime RefundTime { get; set; }

        /// <summary>
        /// 退款状态：
        ///SUCCESS—退款成功
        ///FAIL—退款失败
        ///PROCESSING—退款处理中
        ///NOTSURE—未确定， 需要商户原退款单号重新发起
        ///CHANGE—转入代发，退款到银行发现用户的卡作废或者冻结了，导致原路退款银行卡失败，资金回流到商户的现金帐号，需要商户人工干预，通过线下或者平台转账的方式进行退款。
        /// </summary>
        [HttpParam("refund_status_0")]
        public string RefundStatus { get; set; }

        public RefundNotify ToNotify()
        {
            return new RefundNotify
            {
                AppId = MchId,
                Buyer = "",
                RefundNo = RefundId,
                RefundAmount = (decimal)(RefundFee/100.00),
                TimeEnd = RefundTime,
                TransactionId = TransactionId,
            };
        }
    }
}
