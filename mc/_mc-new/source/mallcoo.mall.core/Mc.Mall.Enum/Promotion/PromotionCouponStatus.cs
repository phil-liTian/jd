using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum
{
    /// <summary>
    /// 发券状态
    /// </summary>
    public enum PromotionCouponStatus
    {
        /// <summary>
        /// 初始化
        /// </summary>
        [Description("初始化")]
        None=1,

        /// <summary>
        /// 发券成功
        /// </summary>
        [Description("发券成功")]
        SendSuccess =10,

        /// <summary>
        /// 发券失败
        /// </summary>
        [Description("发券失败")]
        SendFaile = 20,

        /// <summary>
        /// 发券中
        /// </summary>
        [Description("发券中")]
        Sending = 30,
    }
}
