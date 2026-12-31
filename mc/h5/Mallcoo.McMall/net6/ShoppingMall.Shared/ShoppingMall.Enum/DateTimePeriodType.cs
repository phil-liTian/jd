using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    public enum DateTimePeriodType
    {
        // <summary>
        /// 天
        ///</summary>
        [Description("天")]
        Day = 1,

        /// <summary>
        /// 周
        /// </summary>
        [Description("周")]
        Week = 2,

        /// <summary>
        /// 月
        /// </summary>
        [Description("月")]
        Mouth = 3,

        /// <summary>
        /// 年
        /// </summary>
        [Description("年")]
        YEAR = 4,
    }
}
