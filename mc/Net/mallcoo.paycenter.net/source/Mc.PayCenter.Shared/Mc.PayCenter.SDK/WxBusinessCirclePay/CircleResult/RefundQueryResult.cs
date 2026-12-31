using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxBusinessCirclePay.CircleResult
{
    /// <summary>
    /// 查询退款API
    /// </summary>
    public class RefundQueryResult : WxBusinessCirclePayBaseResult
    {
        /// <summary>
        /// 微信支付退款订单号
        /// </summary>
        public string refund_id { get; set; }

        /// <summary>
        /// 商户系统内部的退款单号，商户系统内部唯一，同一退款单号多次请求只退一笔。 
        /// </summary>
        public string out_refund_no { get; set; }

        /// <summary>
        /// 微信支付交易订单号
        /// </summary>
        public string transaction_id { get; set; }

        /// <summary>
        /// 返回的原交易订单号
        /// </summary>
        public string out_trade_no { get; set; }

        /// <summary>
        /// ORIGINAL：原路退款
        /// BALANCE：退回到余额
        /// OTHER_BALANCE：原账户异常退到其他余额账户
        /// OTHER_BANKCARD：原银行卡异常退到其他银行卡
        /// </summary>
        public string channel { get; set; }

        /// <summary>
        /// 取当前退款单的退款入账方。
        /// 退回银行卡：{银行名称}{卡类型}{卡尾号}
        /// 退回支付用户零钱：支付用户零钱
        /// 退还商户：商户基本账户、商户结算银行账户
        /// 退回支付用户零钱通：支付用户零钱通
        /// </summary>
        public string user_received_account { get; set; }

        /// <summary>
        /// 退款成功时间
        /// </summary>
        public string success_time { get; set; }

        /// <summary>
        /// 1、退款受理时间
        /// </summary>
        public string create_time { get; set; }

        /// <summary>
        /// 退款状态
        /// </summary>
        public string status { get; set; }

        /// <summary>
        /// 订单退款金额信息
        /// </summary>
        public RefundQueryAmount amount { get; set; }

        /// <summary>
        /// 优惠退款信息
        /// </summary>
        public List<promotion_detail> promotion_detail { get; set; }

    }

    public class RefundQueryAmount
    {
        public long refund { get; set; }
        public long payer_refund { get; set; }

        public long discount_refund { get; set; }

        public string currency { get; set; }


    }




}
