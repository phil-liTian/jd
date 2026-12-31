using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxBusinessCirclePay.Request
{
    /// <summary>
    /// 查询电商平台账户实时余额API
    /// </summary>
    public class MerchantFundBalanceQueryRequest
    {
        public string account_type { get; set; }
    }
}
