using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Enum
{
    /// <summary>
    /// 发券结果
    /// </summary>
   public enum DeliveryCouponResultStatus
    {
        /// <summary>
        /// 空
        /// </summary>
        [Description("")]
        None = 0,

        /// <summary>
        /// 已发券
        /// </summary>
        [Description("发券成功")]
        Success = 1,
        /// <summary>
        /// 发券失败
        /// </summary>
        [Description("发券失败")]
        Fail = 2,
        /// <summary>
        /// 发券中
        /// </summary>
        [Description("发券中")]
        Delivering = 3,
        /// <summary>
        /// 部分发券成功，其余失败
        /// </summary>
        [Description("部分发券成功")]
        Partial = 4,
    }
}
