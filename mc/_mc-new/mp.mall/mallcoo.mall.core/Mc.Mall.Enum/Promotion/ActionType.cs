using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum
{
    /// <summary>
    /// 动作类型
    /// </summary>
    public enum ActionType : int
    {
        /// <summary>
        /// 初始化
        /// </summary>
        [Description("初始化")]
        None = 0,

        /// <summary>
        /// 退库存
        /// </summary>
        [Description("退库存")]
        RefundStock = 1,

        /// <summary>
        /// 退积分
        /// </summary>
        [Description("退积分")]
        RefundBonus = 2,

        /// <summary>
        /// 退钱
        /// </summary>
        [Description("退钱")]
        RefundAmount = 4,

        /// <summary>
        /// 退券
        /// </summary>
        [Description("退券")]
        RefundCoupon = 8,

        /// <summary>
        /// 发券
        /// </summary>
        [Description("发券")]
        SendCoupon = 16,
    }
}
