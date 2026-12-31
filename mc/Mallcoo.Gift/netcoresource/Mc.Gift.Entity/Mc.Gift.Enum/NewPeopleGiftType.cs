using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace Mc.Gift.Enum
{
    public enum NewPeopleGiftType
    {
        /// <summary>
        /// 无
        /// </summary>
        [Description("无")]
        Not=0,

        /// <summary>
        /// 固定时段
        /// </summary>
        [Description("固定时段")]
        FixedPeriod =1,

        /// <summary>
        /// 特殊天数
        /// </summary>
        [Description("特殊天数")]
        SpecifiedDay =2
    }
}
