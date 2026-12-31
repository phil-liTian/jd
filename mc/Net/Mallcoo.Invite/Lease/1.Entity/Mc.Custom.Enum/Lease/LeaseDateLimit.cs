using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.Lease
{
    /// <summary>
    /// 租借期限的天数部分
    /// </summary>
    public enum LeaseDateLimit
    {
        /// <summary>
        /// 无
        /// </summary>
        none=-1,
        /// <summary>
        /// 当天
        /// </summary>
        today = 0,
        /// <summary>
        /// 次日
        /// </summary>
        tomorrow = 1,
        /// <summary>
        /// 第三天
        /// </summary>
        dayAfterTomorrow = 2,
        /// <summary>
        /// 第七天
        /// </summary>
        aWeek = 6,
        /// <summary>
        /// 第十五天
        /// </summary>
        halfAMonth = 14

    }
}
