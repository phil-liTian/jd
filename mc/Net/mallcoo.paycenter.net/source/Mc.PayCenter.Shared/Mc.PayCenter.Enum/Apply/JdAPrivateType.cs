using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 京东聚合对私账户归属
    /// </summary>
    public enum JdAPrivateType
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,
        /// <summary>
        /// 个人
        /// </summary>
        [Description("个人")]
        PERSON = 1,
        /// <summary>
        /// 个体
        /// </summary>
        [Description("个体")]
        INDIVIDUAL = 2,
    }
}
