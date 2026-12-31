using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.MemberQuest
{
    /// <summary>
    /// 任务类型
    /// </summary>
    public enum MemberQuestType
    {
        /// <summary>
        /// 永久任务
        /// </summary>
        [Description("永久任务")]
        Forever = 1,

        /// <summary>
        /// 周期任务
        /// </summary>
        [Description("周期任务")]
        Cycle = 2,

        /// <summary>
        /// 限时任务
        /// </summary>
        [Description("限时任务")]
        Period = 3,
    }
}
