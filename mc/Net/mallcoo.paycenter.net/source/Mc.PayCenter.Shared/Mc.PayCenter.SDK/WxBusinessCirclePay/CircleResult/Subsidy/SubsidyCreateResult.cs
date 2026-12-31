using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxBusinessCirclePay.CircleResult
{
    /// <summary>
    /// 请求补差API
    /// </summary>
    public class SubsidyCreateResult : WxBusinessCirclePayBaseResult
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
        /// 微信补差单号，微信系统返回的唯一标识
        /// </summary>
        public string subsidy_id { get; set; }

        /// <summary>
        /// 补差描述
        /// </summary>
        public string description { get; set; }

        /// <summary>
        /// 补差金额
        /// </summary>
        public int amount { get; set; }

        /// <summary>
        /// 补差单状态，枚举值：SUCCESS：补差成功 FAIL：补差失败 REFUND：已全额回退
        /// </summary>
        public string result { get; set; }

        /// <summary>
        /// 补差完成时间
        /// </summary>
        public string success_time { get; set; }
    }
}
