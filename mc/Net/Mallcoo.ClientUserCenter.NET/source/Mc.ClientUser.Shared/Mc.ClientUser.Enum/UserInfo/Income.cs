using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// 收入
    /// </summary>
   public enum Income
    {
        /// <summary>
        /// 3000以下
        /// </summary>
        LessThree = 0,
        /// <summary>
        /// 3000-5000
        /// </summary>
        ThreeFive = 1,
        /// <summary>
        /// 5000-8000
        /// </summary>
        FiveEight = 2,
        /// <summary>
        /// 8000-15000
        /// </summary>
        EightFifteen = 3,
        /// <summary>
        /// 15000-25000
        /// </summary>
        FifteenTwentyFive = 4,
        /// <summary>
        /// 25000以上
        /// </summary>
        HighTwentyFive = 5,
        /// <summary>
        /// 保密
        /// </summary>
        Secret=6
    }
}
