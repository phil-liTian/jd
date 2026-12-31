using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Enum
{
    /// <summary>
    /// 团购排序枚举
    /// </summary>
    public enum TuanSort
    {
        [Description("未知")]
        None = 0,

        [Description("默认权重，创建时间")]
        Hot = 1,

        [Description("创建时间，倒序")]
        Newest = 2,

        [Description("创建时间，顺序")]
        oldest = 3,

        [Description("价格，从高到低")]
        PriceDown = 4,

        [Description("价格，从低到高")]
        PriceUp = 5
    }
}
