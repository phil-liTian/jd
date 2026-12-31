using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Enum.QualificationDiscount
{
    /// <summary>
    /// 限制频次
    /// </summary>
    public enum LimitFrequency
    {
        /// <summary>
        /// 无
        /// </summary>
        [Description("无")]
        NULL = 0,

        /// <summary>
        /// 每日
        /// </summary>
        [Description("每日")]
        Day = 1,

        /// <summary>
        /// 每周
        /// </summary>
        [Description("每周")]
        Week = 2,

        /// <summary>
        /// 每月
        /// </summary>
        [Description("每月")]
        Month = 3,

        /// <summary>
        /// 每年
        /// </summary>
        [Description("每年")]
        Year = 4,
    }
}
