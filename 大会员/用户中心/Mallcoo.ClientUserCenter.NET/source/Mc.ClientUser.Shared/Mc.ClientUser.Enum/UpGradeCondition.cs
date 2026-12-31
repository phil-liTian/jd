using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// 升级条件
    /// </summary>
    public enum UpGradeCondition
    {
        /// <summary>
        /// 金额大于等于
        /// </summary>
        MoneyGreater = 1,

        /// <summary>
        /// 积分大于等于
        /// </summary>
        BonusGreater = 2,
        /// <summary>
        /// 消费积分大于等于
        /// </summary>
        ConsumeBonusGreater = 3,
        /// <summary>
        /// 累计基础消费积分大于等于
        /// </summary>
        CumulativeConsumeBonus = 4,

        /// <summary>
        /// 累计到访频次大于等于
        /// </summary>
        CumulativeVisitrate = 5,
    }
}
