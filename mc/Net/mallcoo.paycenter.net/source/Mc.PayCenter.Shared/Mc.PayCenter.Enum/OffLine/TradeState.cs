using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum.OffLine
{
    public enum TradeState
    {
        /// <summary>
        /// 删除|-1
        /// </summary>
        [Description("删除")]
        Deleted = -1,
        /// <summary>
        /// 正常|1
        /// </summary>
        [Description("正常")]
        Normal = 1,
    }
}
