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
    public class QueryApplyMentStateRequest
    {
        /// <summary>
        /// 外部申请单号
        /// </summary>
        public string OutRequestNo { get; set; }



        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }
    }
}
