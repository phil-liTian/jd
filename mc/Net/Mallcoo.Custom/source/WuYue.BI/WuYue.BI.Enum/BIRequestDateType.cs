using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.BI.Enum
{
    /// <summary>
    /// BI接口的时间分组类型
    /// </summary>
    public enum BIRequestDateType
    {
        /// <summary>
        /// 日
        /// </summary>
        [EnumValue("Day")]
        [Description("日")]
        Day,
        /// <summary>
        /// 周
        /// </summary>
        [EnumValue("Week")]
        [Description("周")]
        Week,
        /// <summary>
        /// 月
        /// </summary>
        [EnumValue("Month")]
        [Description("月")]
        Month,
        /// <summary>
        /// 年
        /// </summary>
        [EnumValue("Year")]
        [Description("年")]
        Year,
    }
}
