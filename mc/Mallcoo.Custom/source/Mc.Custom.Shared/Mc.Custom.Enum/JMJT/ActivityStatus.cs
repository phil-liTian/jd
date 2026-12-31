using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.JMJT
{
    /// <summary>
    /// 金茂集团
    /// 签到活动状态
    /// </summary>
    public enum ActivityStatus
    {
        /// <summary>
        /// 无实际意义
        /// </summary>
        [Description("无实际意义")]
        None,
        /// <summary>
        /// 未开始
        /// </summary>
        [Description("未开始")]
        未开始,
        /// <summary>
        /// 进行中
        /// </summary>
        [Description("进行中")]
        进行中,
        /// <summary>
        /// 已结束
        /// </summary>
        [Description("已结束")]
        已结束
    }
}
