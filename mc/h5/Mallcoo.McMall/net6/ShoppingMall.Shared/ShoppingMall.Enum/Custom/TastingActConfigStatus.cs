using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Custom
{
    /// <summary>
    /// 品鉴会活动状态
    /// </summary>
    [Description("品鉴会活动状态")]
    public enum TastingActConfigStatus
    {
        /// <summary>
        /// 无意义 | 0
        /// </summary>
        [Description("")]
        None = 0,

        /// <summary>
        /// 未开始 | 1
        /// </summary>
        [Description("未开始")]
        UnStarted = 1,

        /// <summary>
        /// 进行中 | 2
        /// </summary>
        [Description("进行中")]
        Started = 2,

        /// <summary>
        /// 已结束 | 3
        /// </summary>
        [Description("已结束")]
        Finished = 3
    }
}
