using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxBusinessCirclePay.CircleResult
{
    /// <summary>
    /// 查询二级商户账户实时余额API
    /// </summary>
    public class FundBalanceQueryResult : WxBusinessCirclePayBaseResult
    {
        /// <summary>
        /// 二级商户号
        /// </summary>
        public string sub_mchid { get; set; }

        /// <summary>
        /// 可用余额
        /// </summary>
        public long available_amount { get; set; }

        /// <summary>
        /// 不可用余额
        /// </summary>
        public long pending_amount { get; set; }
    }
}
