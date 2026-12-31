using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.CcbPay
{
    public class CCBMinUnifiedResponse
    {
        /// <summary>
        /// 统一下单结果
        /// </summary>
        public bool SUCCESS { get; set; }

        /// <summary>
        ///支付地址
        /// </summary>
        public string PAYURL { get; set; }
    }
}
