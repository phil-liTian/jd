using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// 降级条件
    /// </summary>
    public enum DeGradeCondition
    {
        /// <summary>
        /// 积分小于
        /// </summary>
        BonusLess = 1,
        /// <summary>
        /// 金额小于
        /// </summary>
        MoneyLess = 2,
        /// <summary>
        /// 消费次数小于
        /// </summary>
        ConsumeTimeLess = 3,
        /// <summary>
        /// 消费积分小于
        /// </summary>
        ConsumeBonusLess = 4,
        /// <summary>
        /// 最高单日消费金额小于
        /// </summary>
        DayConsumeLess = 5,

        /// <summary>
        /// 累计基础消费积分小于
        /// </summary>
        CumulativeConsumeBonus = 6,

        /// <summary>
        /// 累计到访频次小于
        /// </summary>
        CumulativeVisitrate = 7,

    }
}
