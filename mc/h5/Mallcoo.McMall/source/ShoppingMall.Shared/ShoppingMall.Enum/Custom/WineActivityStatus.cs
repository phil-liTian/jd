using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Custom
{
    /// <summary>
    /// 酒局活动状态
    /// </summary>
    [Description("活动状态")]
    public enum WineActivityStatus
    {
        /// <summary>
        /// 无意义 | 0
        /// </summary>
        [Description("")]
        None = 0,

        /// <summary>
        /// 进行中
        /// </summary>
        [Description("进行中")]
        InProgress = 10,

        /// <summary>
        /// 已合成
        /// </summary>
        [Description("已合成")]
        Composed = 20,

    }
}
