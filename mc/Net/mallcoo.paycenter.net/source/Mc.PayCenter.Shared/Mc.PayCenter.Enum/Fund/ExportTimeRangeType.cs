using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    [Description("导出时间范围")]
    public enum ExportTimeRangeType
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,
        /// <summary>
        /// 自定义时间段
        /// </summary>
        [Description("自定义时间段")]
        CustomizePeriod = 1,
        /// <summary>
        /// 整月时间段
        /// </summary>
        [Description("整月时间段")]
        WholeMonthPeriod = 2,
        /// <summary>
        /// 全部时间
        /// </summary>
        [Description("全部时间")]
        AllTime = 3,
        /// <summary>
        /// 跨月
        /// </summary>
        [Description("跨月")]
        MonthSpan =4,
    }
}
