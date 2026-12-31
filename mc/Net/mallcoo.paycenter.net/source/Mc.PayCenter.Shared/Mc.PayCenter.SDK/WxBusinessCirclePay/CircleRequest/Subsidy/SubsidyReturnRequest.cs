using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxBusinessCirclePay.CircleRequest
{
    /// <summary>
    /// 请求补差回退API
    /// </summary>
    public class SubsidyReturnRequest
    {
        /// <summary>
        /// 补差的电商平台二级商户，填写微信支付分配的商户号
        /// </summary>
        public string sub_mchid { get; set; }

        /// <summary>
        /// 商户系统内部的补差回退单号，在商户系统内部唯一，只能是数字、大小写字母_-|*@ ，同一补差回退单号多次请求等同一次
        /// </summary>
        public string out_order_no { get; set; }

        /// <summary>
        /// 微信支付订单号
        /// </summary>
        public string transaction_id { get; set; }

        /// <summary>
        /// 微信退款单号，微信系统退款返回的唯一标识
        /// </summary>
        public string refund_id { get; set; }

        /// <summary>
        /// 补差回退金额，单位为分，只能为整数，不能超过补差单的补差金额
        /// </summary>
        public long amount { get; set; }

        /// <summary>
        /// 补差回退描述，查询的时候原样带回
        /// </summary>
        public string description { get; set; }

    }
}
