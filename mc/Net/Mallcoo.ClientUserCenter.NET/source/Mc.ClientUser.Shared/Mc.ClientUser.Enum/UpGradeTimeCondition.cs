using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// 升级条件
    /// </summary>
    public enum UpGradeTimeCondition
    {
        /// <summary>
        /// 无时间限制
        /// </summary>
        AllTime = 1,
        /// <summary>
        /// 最近一年
        /// </summary>
        RecentlyOneYear=2,
        /// <summary>
        /// 当天
        /// </summary>
        CurrentDay=3,
        /// <summary>
        /// 当月
        /// </summary>
        CurrentMonth=4,
        /// <summary>
        /// 连续三个月
        /// </summary>
        ForThreeMonth=11,
        /// <summary>
        /// 本财年
        /// </summary>
        FiscalYear=5,
        /// <summary>
        /// 办卡之日起n年内
        /// </summary>
        TotalYear=6,
        /// <summary>
        /// 变为当前等级之日起n年内
        /// </summary>
        CurrentTotalYear=7,
        /// <summary>
        /// 最近30天
        /// </summary>
        RecentlyOneThirtyDays=8,
        /// <summary>
        /// 最近90天
        /// </summary>
        RecentlyOneNinetyDays = 9,
        /// <summary>
        /// 最近180天
        /// </summary>
        RecentlyOne180Days = 10,

    }
}
