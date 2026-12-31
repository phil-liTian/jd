using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace Mc.Gift.Enum
{
    /// <summary>
    /// 高级限购设置
    /// </summary>
    public enum AdvancedRestriction
    {
        /// <summary>
        /// 每日
        /// </summary>
        [Description("每日循环")]
        EveryDay = 1,

        /// <summary>
        /// 每周
        /// </summary>
        [Description("每周循环")]
        EveryWeek = 2,

        /// <summary>
        /// 每月
        /// </summary>
        [Description("每月循环")]
        EveryMonth = 3,

    }

    public enum WeekRestriction
    {
        [Description("不限制")]
        NoLimit = 0,
        [Description("周一")]
        Monday = 1,
        [Description("周二")]
        Tuesday = 2,
        [Description("周三")]
        Wednesday =3,
        [Description("周四")]
        Thursday = 4,
        [Description("周五")]
        Friday = 5,
        [Description("周六")]
        Saturday = 6,
        [Description("周日")]
        Sunday = 7
    }
}
