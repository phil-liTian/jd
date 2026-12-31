using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.Enum
{
    /// <summary>
    /// 触发条件
    /// </summary>
    public enum TriggerType
    {
        [Description("首次进入")]
        /// <summary>
        /// 首次进入
        /// </summary>
        First = 1,

        [Description("每次进入")]
        /// <summary>
        /// 每次进入
        /// </summary>
        Always = 2,

        //[Description("每日进入")]
        ///// <summary>
        ///// 每日进入
        ///// </summary>
        //EveryDay = 3,
    }

    /// <summary>
    ///专门为浮动广告做的 触发条件
    /// </summary>
    public enum FloatType
    {
        [Description("首次进入")]
        /// <summary>
        /// 首次进入
        /// </summary>
        First = 1,

        [Description("每次进入")]
        /// <summary>
        /// 每次进入
        /// </summary>
        Always = 2,

        [Description("一天一次")]
        /// <summary>
        /// 每日进入
        /// </summary>
        EveryDay = 3,
    }


}
