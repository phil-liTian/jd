using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mc.Park.Enum
{
    /// <summary>
    /// 时间段枚举，按照升序来降低级别度（及0级别最高）
    /// </summary>
    public enum BonusConvertTimeType
    {
        /// <summary>
        /// 固定时段
        /// </summary>
        [Description("固定时段")]
        PlanTime = 0,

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
        /// 周末
        /// </summary>
        [Description("周末")]
        Weekend = 3,

        /// <summary>
        /// 全部时段
        /// </summary>
        [Description("全部时段")]
        AllTime = 4,
    }
}
