using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 
    /// </summary>
    public class ApplyMentOrderRequest
    {
        /// <summary>
        /// 申请人ID
        /// </summary>
        public long ApplyUserId { get; set; }
        /// <summary>
        /// 申请人姓名
        /// </summary>
        public string ApplyUserName { get; set; }
        /// <summary>
        /// 商户Id
        /// </summary>
        public long MchId { get; set; }
    }
}
