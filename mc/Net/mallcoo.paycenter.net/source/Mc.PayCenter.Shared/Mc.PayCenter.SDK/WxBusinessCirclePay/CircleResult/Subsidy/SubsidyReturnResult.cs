using Mc.PayCenter.SDK.WxPayNew.WxResult;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxBusinessCirclePay.CircleResult
{
    /// <summary>
    /// 请求补差回退API
    /// </summary>
    public class SubsidyReturnResult : WxBusinessCirclePayBaseResult
    {
        /// <summary>
        /// 补差的电商平台二级商户，填写微信支付分配的商户号
        /// </summary>
        public string sub_mchid { get; set; }

        /// <summary>
        /// 微信支付订单号
        /// </summary>
        public string transaction_id { get; set; }

        /// <summary>
        /// 微信补差回退单号，微信补差回退系统返回的唯一标识
        /// </summary>
        public string subsidy_refund_id { get; set; }

        /// <summary>
        /// 微信退款单号，微信系统退款返回的唯一标识
        /// </summary>
        public string refund_id { get; set; }

        /// <summary>
        /// 商户系统内部的补差回退单号，在商户系统内部唯一，只能是数字、大小写字母_-|*@ ，同一补差回退单号多次请求等同一次
        /// </summary>
        public string out_order_no { get; set; }

        /// <summary>
        /// 补差回退金额 
        /// </summary>
        public int amount { get; set; }

        /// <summary>
        /// 补差回退描述
        /// </summary>
        public string description { get; set; }

        /// <summary>
        /// 补差回退结果，枚举值：SUCCESS：成功 FAIL：失败
        /// </summary>
        public string result { get; set; }

        /// <summary>
        /// 补差回退完成时间
        /// </summary>
        public string success_time { get; set; }

    }
}
