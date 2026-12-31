using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Enum
{
    /// <summary>
    /// 团购活动分类
    /// </summary>
    public enum TuanActivityType
    {

        /// <summary>
        /// 空
        /// </summary>
        [Description("空")]
        None = 0,
        /// <summary>
        /// 全局限量购买
        /// </summary>
        [Description("全局限量购买")]
        GlobalLimitBuy = 1,
        /// <summary>
        /// 循环开团
        /// </summary>
        [Description("循环开团")]
        Cycle = 2,
    }
}
