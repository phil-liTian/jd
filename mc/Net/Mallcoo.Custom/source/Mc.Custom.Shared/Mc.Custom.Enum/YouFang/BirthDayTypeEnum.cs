using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.YouFang
{
    /// <summary>
    /// 生日类型
    /// </summary>
    public enum BirthDayTypeEnum
    {
        /// <summary>
        /// 无
        /// </summary>
        [Description("无")]
        None = 0,
        /// <summary>
        /// 当天
        /// </summary>
        [Description("当天")]
        SameDay = 1,
        /// <summary>
        /// 当月
        /// </summary>
        [Description("当月")]
        SameMonth = 2

    }
}
