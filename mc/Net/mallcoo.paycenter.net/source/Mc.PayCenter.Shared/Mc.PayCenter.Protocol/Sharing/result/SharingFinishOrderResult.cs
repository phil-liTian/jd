using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 完结分账结果
    /// </summary>
    public class SharingFinishOrderResult
    {
        /// <summary>
        /// 支付中心完结分账单号
        /// </summary>
        public string PayFinishSharingOrderId { get; set; }
    }
}
