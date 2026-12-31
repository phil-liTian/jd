using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol.Responses
{
    /// <summary>
    /// 
    /// </summary>
    public class ApplyMentOrderResponse
    {
        /// <summary>
        /// 进件订单ID
        /// </summary>
        public string ApplyMentOrderId { get; set; }
        /// <summary>
        /// 渠道返还订单ID
        /// </summary>
        public string ChannelOrderId { get; set; }
    }
}
