using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.MemberQuest
{
    /// <summary>
    /// 任务循环周期
    /// </summary>
    public enum MemberQuestCycleType
    {
        [Description("每日")]
        Day = 1,

        [Description("每周")]
        Week = 2,

        [Description("每月")]
        Month = 3,

        [Description("每年")]
        Year = 4,

    }
}
