using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Enum
{
    /// <summary>
    /// 活动商品限购类型
    /// </summary>
    public enum GoodsLimitType
    {
        /// <summary>
        /// 空
        /// </summary>
        [Description("空")]
        None = 0,
        /// <summary>
        /// 按商品种类
        /// </summary>
        [Description("按商品种类")]
        GoodsKind = 1,
        /// <summary>
        /// 按购买机会
        /// </summary>
        [Description("按购买机会")]
        BuyChance = 2,
    }
}
