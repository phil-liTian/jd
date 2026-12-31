using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Enum.Event
{
    /// <summary>
    /// 活动优惠状态
    /// </summary>
    public enum EventStateType
    {
        /// <summary>
        /// 即将开始
        /// </summary>
        [Description("即将开始")]
        NoStart = 1,
        /// <summary>
        /// 进行中
        /// </summary>
        [Description("进行中")]
        InProgress = 2,
        /// <summary>
        /// 已结束
        /// </summary>
        [Description("已结束")]
        Over = 3,
    }
}
