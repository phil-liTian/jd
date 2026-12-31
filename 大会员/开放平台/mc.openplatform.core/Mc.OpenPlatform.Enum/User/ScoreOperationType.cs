using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Enum
{
    /// <summary>
    /// 用户积分操作类型
    /// </summary>
    [Description("用户积分操作类型")]
    public enum ScoreOperationType : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 减少
        /// </summary>
        [Description("减少")]
        Subtract = 1,

        /// <summary>
        /// 增加
        /// </summary>
        [Description("增加")]
        Plus = 2,
    }
}
