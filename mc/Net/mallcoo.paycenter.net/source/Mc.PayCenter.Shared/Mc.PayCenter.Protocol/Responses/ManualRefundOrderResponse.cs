using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 手动退款单数量查询
    /// </summary>
   public class ManualRefundOrderResponse
    {
        /// <summary>
        /// 手动退款单数量
        /// </summary>
        public long ManualRefundOrderCount { get; set; }

        /// <summary>
        /// 点击之后跳转地址
        /// </summary>
        public string RedirectUrl { get; set; }
    }
}
