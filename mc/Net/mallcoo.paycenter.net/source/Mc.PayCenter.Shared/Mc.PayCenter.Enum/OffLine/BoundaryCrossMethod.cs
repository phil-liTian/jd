using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum.OffLine
{
    public enum BoundaryCrossMethod
    {
        /// <summary>
        /// none
        /// </summary>
        [Description("None")]
        None=0,
        /// <summary>
        /// 入
        /// </summary>
        [Description("入")]
        In,
        /// <summary>
        /// 出
        /// </summary>
        [Description("出")]
        Out
    }
}
