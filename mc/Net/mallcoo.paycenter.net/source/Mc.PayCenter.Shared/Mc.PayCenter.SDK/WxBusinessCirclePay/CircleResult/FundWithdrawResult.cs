using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxBusinessCirclePay.CircleResult
{
    public class FundWithdrawResult : WxBusinessCirclePayBaseResult
    {
        /// <summary>
        /// 二级商户号
        /// </summary>
        public string sub_mchid { get; set; }

        /// <summary>
        /// 微信支付提现单号
        /// </summary>
        public string withdraw_id { get; set; }

        /// <summary>
        /// 商户提现单号
        /// </summary>
        public string out_request_no { get; set; }
    }
}
