using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// 升降级时间年条件
    /// </summary>
    public enum GradeYearCondition
    {
        /// <summary>
        /// 一年
        /// </summary>
        [Description("一年")]
        OneYear=1,

        /// <summary>
        /// 二年
        /// </summary>
        [Description("二年")]
        TwoYear = 2,

        /// <summary>
        /// 三年
        /// </summary>
        [Description("三年")]
        ThreeYear =3,

        /// <summary>
        /// 四年
        /// </summary>
        [Description("四年")]
        FourYear =4,

        /// <summary>
        /// 五年
        /// </summary>
        [Description("五年")]
        FiveYear = 5,

        /// <summary>
        /// 3个月内
        /// </summary>
        [Description("3个月")]
        ThreeMonth = 63,

        /// <summary>
        /// 6个月内
        /// </summary>
        [Description("6个月")]
        SixMonth = 66,

        /// <summary>
        /// 9个月内
        /// </summary>
        [Description("9个月")]
        NineMonth = 69,

        /// <summary>
        /// 自定义年
        /// </summary>
        [Description("自定义年")]
        CustomYear = 1000,

        /// <summary>
        /// 自定义月
        /// </summary>
        [Description("自定义月")]
        CustomMonth = 1001,

        /// <summary>
        /// 自定义日
        /// </summary>
        [Description("自定义日")]
        CustomDay = 1002,

        /// <summary>
        /// 年后的指定日期
        /// </summary>
        [Description("年后的指定日期")]
        CustomYearOnDate = 1003,
    }
}
