using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Enum
{
    public enum BonusClearYear
    {
        /// <summary>
        /// 本年度
        /// </summary>
        [Description("本年度")]
        CurrentYear=0,

        /// <summary>
        /// 去年
        /// </summary>
        [Description("去年")]
        LastYear=1,

        /// <summary>
        /// 前年
        /// </summary>
        [Description("前年")]
        BeforeYear=2
    }
}
