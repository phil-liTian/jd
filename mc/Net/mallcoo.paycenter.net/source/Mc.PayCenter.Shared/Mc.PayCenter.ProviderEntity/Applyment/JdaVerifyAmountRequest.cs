using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.ProviderEntity
{
    /// <summary>
    /// 京东验证打款金额请求参数
    /// </summary>
    public class JdaVerifyAmountRequest
    {
        /// <summary>
        /// 打款金额，以分为单位
        /// </summary>
        public int Amount { get; set; }
    }
}
