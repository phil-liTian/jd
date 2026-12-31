using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace Mc.Gift.Enum
{
    /// <summary>
    /// 到货提醒状态
    /// </summary>
    public enum ArrivalNoticeStatus
    {
        /// <summary>
        /// 未通知
        /// </summary>
        [Description("未通知")]
        UnNotice,

        /// <summary>
        /// 已通知
        /// </summary>
        [Description("已通知")]
        Noticed,


        /// <summary>
        /// 取消通知
        /// </summary>
        [Description("取消通知")]
        CancelNotice
    }
}
