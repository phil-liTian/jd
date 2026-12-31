using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum
{
    /// <summary>
    /// 积分状态
    /// </summary>
    public enum PromotionBonusStatus
    {
        /// <summary>
        /// 初始化
        /// </summary>
        [Description("初始化")]
        None =0,

        /// <summary>
        /// 扣减成功
        /// </summary>
        [Description("扣减成功")]
        DeductingSuccess=10,

        /// <summary>
        /// 扣减失败
        /// </summary>
        [Description("扣减失败")]
        DeductingFaile = 20,

        /// <summary>
        /// 退还成功
        /// </summary>
        [Description("退还成功")]
        ReturnSuccess =30,

        /// <summary>
        /// 退还失败
        /// </summary>
        [Description("退还失败")]
        ReturnFaile = 40,

        /// <summary>
        /// 退还中
        /// </summary>
        [Description("退还中")]
        Returning = 50,
    }
}
