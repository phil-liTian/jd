using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.XTD
{
    /// <summary>
    /// 积分扣除状态
    /// </summary>
    public enum ReduceFeeStatus
    {
        /// <summary>
        /// 未知
        /// </summary>
        [Description("未知")]
        UnKnow = -1,

        /// <summary>
        /// 未扣减
        /// </summary>
        [Description("未扣减")]
        UnReduce = 0,

        /// <summary>
        /// 已扣
        /// </summary>
        [Description("扣减成功")]
        Reduced = 1,

        /// <summary>
        /// 超时
        /// </summary>
        [Description("扣减超时")]
        Timeout = 2,

        /// <summary>
        /// 已退还
        /// </summary>
        [Description("已退还")]
        Returned = 3,

        /// <summary>
        /// 扣减失败
        /// </summary>
        [Description("扣减失败")]
        Failed = 4,

        /// <summary>
        /// 部分已退还
        /// </summary>
        [Description("退还超时")]
        ReturnedTimeout = 5,

        /// <summary>
        /// 退还失败
        /// </summary>
        [Description("退还失败")]
        ReturnedFail = 6,
    }
}
