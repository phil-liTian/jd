using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 支付场景
    /// </summary>
    public enum TradeScene
    {
        /// <summary>
        /// 无意义
        /// </summary>
        [Description("无意义")]
        None = 0,

        /// <summary>
        /// 线上
        /// </summary>
        [Description("线上")]
        OnLine = 1,

        /// <summary>
        /// 线下
        /// </summary>
        [Description("线下")]
        OffLine = 2
    }
}
