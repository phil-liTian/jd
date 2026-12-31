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
    public class GetFundBalanceRequest
    {
        /// <summary>
        /// 
        /// </summary>
        public long MchId { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public long MallId { get; set; }
    }
}
