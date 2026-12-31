using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Market.Client.Contract
{
    /// <summary>
    /// 回滚订单返回参数
    /// </summary>
    public class RollBackOrderResponse
    {
        /// <summary>
        /// 回滚结果
        /// </summary>
        public bool rollbackRes { get; set; }
    }
}
