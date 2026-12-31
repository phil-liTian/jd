using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Custom
{
    /// <summary>
    /// 分销-费用类型
    /// </summary>
    public enum DrpChargeType
    {
        /// <summary>
        /// 佣金
        /// </summary>
        Brokerage = 1,

        /// <summary>
        /// 上级佣金
        /// </summary>
        SuperiorBkge = 2,

        /// <summary>
        /// 货款
        /// </summary>
        Payment=3,

        /// <summary>
        /// 平台包装费
        /// </summary>
        PlatformPkgFee = 4,

        /// <summary>
        /// 平台抽成
        /// </summary>
        PlatformSvcFee = 5,

        /// <summary>
        /// 平台复购抽成
        /// </summary>
        PlatformReBkgeFee = 6,

        /// <summary>
        /// 平台订货抽成
        /// </summary>
        PlatformOrderBkge=7,

        /// <summary>
        /// 押金
        /// </summary>
        CashPledge=8,

        /// <summary>
        /// 存储服务费
        /// </summary>
        StoreServiceFee=9,

        /// <summary>
        /// 其它
        /// </summary>
        Other=99,
    }
}
