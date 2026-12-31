using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// 积分规则层级（标准版的积分规则，区别于项目版 by liangjuntang 2015.10.13）
    /// </summary>
    public enum MBonusRuleLevel
    {
        /// <summary>
        ///全局层|1（一般指本商场所有商户）
        /// </summary>
        Mall = 1,

        /// <summary>
        ///业态层|2
        /// </summary>
        Commercial = 2,

        /// <summary>
        /// 商户层|3
        /// </summary>
        Shop = 3
    }

    /// <summary>
    /// 积分计算方式
    /// </summary>
    public enum MBonusComputingMode
    {
        /// <summary>
        /// 四舍五入
        /// </summary>
        Rounding = 1,
        /// <summary>
        /// 逢一进位
        /// </summary>
        CarryOn = 2,
        /// <summary>
        /// 舍弃小数
        /// </summary>
        LostSmallNum = 3,
        /// <summary>
        /// 保留小数
        /// </summary>
        KeepSmallNum = 4
    }

}
