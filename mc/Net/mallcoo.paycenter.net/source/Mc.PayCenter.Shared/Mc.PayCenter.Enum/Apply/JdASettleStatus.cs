using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 京东聚合支付进件结算状态
    /// </summary>
    public enum JdASettleStatus
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 未审核
        /// </summary>
        [Description("未审核")]
        INIT = 1,

        /// <summary>
        /// 已开通
        /// </summary>
        [Description("已开通")]
        OPEN = 2,

        /// <summary>
        /// 已关闭
        /// </summary>
        [Description("已关闭")]
        CLOSE = 4,
    }
}
