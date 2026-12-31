using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.Shop
{
    /// <summary>
    /// 商户折扣配置状态
    /// </summary>
    public enum ShopDiscountConfigStatus
    {
        /// <summary>
        /// 无意义
        /// </summary>
        None = 0,
        /// <summary>
        /// 已生效
        /// </summary>
        [Description("已生效")]
        Active = 1,
        /// <summary>
        /// 待生效
        /// </summary>
        [Description("待生效")]
        WatiActive = 2,
        /// <summary>
        /// 已冻结
        /// </summary>
        [Description("已冻结")]
        Freeze = 3,
        /// <summary>
        /// 已失效
        /// </summary>
        [Description("已失效")]
        Invalid = 4,
    }
}
