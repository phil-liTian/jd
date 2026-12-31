using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mc.Park.Enum
{
    /// <summary>
    /// 时间段枚举
    /// </summary>
    public enum ConvertTimeType
    {
        /// <summary>
        /// 无意义
        /// </summary>
        [Description("无意义")]
        None = 0,
        /// <summary>
        /// 法定节假日
        /// </summary>
        [Description("法定节假日")]
        Holiday = 1,

        /// <summary>
        /// 工作日
        /// </summary>
        [Description("工作日")]
        Workday = 2,

        /// <summary>
        /// 指定星期
        /// </summary>
        [Description("指定星期")]
        WeekDays = 3,
    }
}
