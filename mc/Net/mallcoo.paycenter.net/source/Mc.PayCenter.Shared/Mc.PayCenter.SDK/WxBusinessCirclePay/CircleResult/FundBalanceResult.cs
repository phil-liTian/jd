using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxBusinessCirclePay.CircleResult
{
    public class FundBalanceResult : WxBusinessCirclePayBaseResult
    {
        /// <summary>
        /// 电商平台二级商户号，由微信支付生成并下发
        /// </summary>
        public string sub_mchid { get; set; }

        /// <summary>
        /// 可用余额（单位：分），此余额可做提现操作
        /// </summary>
        public long available_amount { get; set; }

        /// <summary>
        /// 不可用余额（单位：分）
        /// </summary>
        public long pending_amount { get; set; }
    }
}
