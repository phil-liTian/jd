using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// 降级条件
    /// </summary>
    public enum DeGradeTimeCondition
    {
       
        /// <summary>
        /// 最近一年
        /// </summary>
        RecentlyOneYear = 1,

        /// <summary>
        /// 本财年
        /// </summary>
        FiscalYear=2,

        /// <summary>
        /// 变为当前等级之日起n年内
        /// </summary>
        CurrentTotalYear = 3,
    }
}
