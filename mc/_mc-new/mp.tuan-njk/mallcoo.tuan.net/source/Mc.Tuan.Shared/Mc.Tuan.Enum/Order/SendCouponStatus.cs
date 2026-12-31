using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Enum
{
    /// <summary>
    /// 发券状态
    /// </summary>
    public enum SendCouponStatus
    {
        /// <summary>
        /// 空
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        /// 未发券
        /// </summary>
        [Description("未发券")]
        Waiting = 10,
        /// <summary>
        /// 发券失败
        /// </summary>
        [Description("发券失败")]
        Fail = 20,
        /// <summary>
        /// 已发券
        /// </summary>
        [Description("已发券")]
        Success = 30,
        /// <summary>
        /// 部分发券
        /// </summary>
        [Description("部分发券")]
        Partial = 40,
        /// <summary>
        /// 发券中
        /// </summary>
        [Description("发券中")]
        Delivering = 50,
    }
}
