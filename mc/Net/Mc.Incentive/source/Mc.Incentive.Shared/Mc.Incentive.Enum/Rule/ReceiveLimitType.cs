using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Enum
{
    /// <summary>
    /// 领取限制类型
    /// </summary>
    [Description("领取限制类型")]
    public enum ReceiveLimitType : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 无领取数量限制
        /// </summary>
        [Description("无领取数量限制")]
        Infinite = 1,

        /// <summary>
        /// 每人每次只可领一份
        /// </summary>
        [Description("每人每次只可领一份")]
        PerPersonPerTimeOne = 2,

        /// <summary>
        /// 每人每次领取数量限制 | 3
        /// </summary>
        [Description("每人每次领取数量限制")]
        PerPersonPerTimeQuantity = 3,
    }
}
