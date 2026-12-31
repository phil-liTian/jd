using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 关闭支付协议的免密支付功能
    /// </summary>
    public class CloseNoSecPayResponse
    {
        /// <summary>
        /// 是否已经关闭免密支付功能
        /// </summary>
        public bool IsClosed { get; set; }
    }
}
