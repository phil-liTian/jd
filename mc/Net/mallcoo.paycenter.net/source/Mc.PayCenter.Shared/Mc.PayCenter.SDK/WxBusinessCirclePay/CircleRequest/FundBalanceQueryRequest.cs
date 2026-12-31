using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxBusinessCirclePay.CircleRequest
{
    /// <summary>
    /// 查询二级商户账户实时余额API
    /// </summary>
    public class FundBalanceQueryRequest
    {
        /// <summary>
        /// 二级商户号
        /// </summary>
        public string sub_mchid { get; set; }
    }
}
