using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;

namespace Mc.PayCenter.SDK.WftPay.WeiXin.Request
{
    /// <summary>
    /// 退款请求参数
    /// </summary>
    public class RefundRequest : RequestBase
    {
        /// <summary>
        /// 商户系统内部的订单号, out_trade_no和transaction_id至少一个必填，同时存在时transaction_id优先
        /// </summary>
        [HttpParam("out_trade_no")]
        public string OutTradeNo { get; set; }

        /// <summary>
        /// 平台订单号, out_trade_no和transaction_id至少一个必填，同时存在时transaction_id优先
        /// </summary>
        [HttpParam("transaction_id")]
        public string TransactionId { get; set; }

        /// <summary>
        /// 商户退款单号，32个字符内、可包含字母,确保在商户系统唯一。同个退款单号多次请求，平台当一个单处理，只会退一次款。如果出现退款不成功，请采用原退款单号重新发起，避免出现重复退款。
        /// </summary>
        [HttpParam("out_refund_no")]
        public string OutRefundNo { get; set; }

        /// <summary>
        /// 订单总金额，单位为分
        /// </summary>
        [HttpParam("total_fee")]
        public int TotalFee { get; set; }

        /// <summary>
        /// 退款总金额,单位为分,可以做部分退款
        /// </summary>
        [HttpParam("refund_fee")]
        public int RefundFee { get; set; }

        /// <summary>
        /// 操作员帐号,默认为商户号
        /// </summary>
        [HttpParam("op_user_id")]
        public string OpUserId { get; set; }

        /// <summary>
        /// ORIGINAL-原路退款，默认
        /// </summary>
        [HttpParam("refund_channel")]
        public string RefundChannel { get; set; }

        public RefundRequest(RefundOrder order,WftWxAccount account) : base(account, "unified.trade.refund")
        {
            OutTradeNo = order.PayOrderId;
            OutRefundNo = order.Id;
            TotalFee = (int)(order.OrderAmount*100);
            RefundChannel = "ORIGINAL";
            RefundFee = (int) (order.RefundAmount*100);
            OpUserId = account.MchId;
        }
    }
}
