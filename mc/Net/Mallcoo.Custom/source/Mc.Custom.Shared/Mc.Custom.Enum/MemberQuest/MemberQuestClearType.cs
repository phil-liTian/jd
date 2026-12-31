using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.MemberQuest
{
    /// <summary>
    /// 任务达成类型
    /// </summary>
    public enum MemberQuestClearType
    {
        /// <summary>
        /// 按IMS触发次数
        /// </summary>
        [Description("按IMS触发次数")]
        IMSActiveNum = 0,
        /// <summary>
        /// 按消费次数
        /// </summary>
        [Description("按消费笔数")]
        ConsumeNum = 1,

        /// <summary>
        /// 按消费金额
        /// </summary>
        [Description("按消费金额")]
        ConsumeAmount = 2,
    }
}
