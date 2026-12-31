using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxBusinessCirclePay.CircleRequest
{
    /// <summary>
    /// 商户提现单号查询
    /// </summary>
    public class FundWithdrawStateQueryRequest
    {
        /// <summary>
        /// 二级商户号
        /// </summary>
        public string sub_mchid { get; set; }

        /// <summary>
        /// 商户提现单号
        /// </summary>
        public string out_request_no { get; set; }
    }
}
