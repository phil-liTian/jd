using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 添加分账方
    /// </summary>
    public class RecieversAddRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 商户Id
        /// </summary>
        public long MchId { get; set; }

    }
}
