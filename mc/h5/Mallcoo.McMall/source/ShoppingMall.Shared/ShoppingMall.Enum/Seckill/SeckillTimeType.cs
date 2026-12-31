using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 活动开始或结束类型
    /// </summary>
    public enum SeckillTimeType
    {
        /// <summary>
        /// 距开开始还剩多长时间
        /// </summary>
        [Description("距开开始还有多长时间")]
        ToBegin=1,

        /// <summary>
        /// 距结束还剩多长时间
        /// </summary>
        [Description("距结束还剩多长时间")]
        ToEnd = 2,

        /// <summary>
        /// 距结束还剩多长时间
        /// </summary>
        [Description("距下次开始还有多长时间")]
        NextBegin = 3,

        /// <summary>
        /// 已结束
        /// </summary>
        [Description("已结束")]
        End =4,
    }
}
