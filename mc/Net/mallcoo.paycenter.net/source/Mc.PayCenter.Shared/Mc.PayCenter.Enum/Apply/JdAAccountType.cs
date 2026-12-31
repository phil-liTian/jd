using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 京东聚合支付账户类型
    /// </summary>
    public enum JdAAccountType
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 对公
        /// </summary>
        [Description("对公")]
        PUBLIC = 1,

        /// <summary>
        /// 对私
        /// </summary>
        [Description("对私")]
        PRIVATE = 2,
    }
}
