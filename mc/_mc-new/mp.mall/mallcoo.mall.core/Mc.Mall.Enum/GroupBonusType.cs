using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum
{
    /// <summary>
    /// 集团会员积分模式
    /// </summary>
  public enum GroupBonusType:int
    {
        /// <summary>
        /// 未知|0
        /// </summary>
        UnKnown = 0,
        /// <summary>
        /// 全集团会员积分通|1
        /// </summary>
        AllGroupBonus = 1,

        /// <summary>
        /// 集团下部分项目会员积分通|2
        /// </summary>
        PartGroupBonus = 2,
        /// <summary>
        /// 每个项目单独会员积分体系|3
        /// </summary>
        SingleGroupBonus = 3,
    }
}
