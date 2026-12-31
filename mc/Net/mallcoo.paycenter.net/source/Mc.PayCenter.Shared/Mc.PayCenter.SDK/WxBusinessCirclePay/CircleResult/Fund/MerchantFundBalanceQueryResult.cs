using Mc.PayCenter.SDK.WxPayNew.WxResult;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxBusinessCirclePay.CircleResult
{
    /// <summary>
    /// 查询电商平台账户实时余额API
    /// </summary>
    public class MerchantFundBalanceQueryResult : WxPayNewBaseResult
    {
        /// <summary>
        /// 可用余额（单位：分），此余额可做提现操作。 
        /// </summary>
        public string available_amount { get; set; }

        /// <summary>
        /// 不可用余额（单位：分）
        /// </summary>
        public string pending_amount { get; set; }
    }
}
