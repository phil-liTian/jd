using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Enum
{
    /// <summary>
    /// 数据状态类型
    /// </summary>
    [Description("数据状态类型")]
    public enum StateType : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 删除|-1
        /// </summary>
        [Description("删除")]
        Deleted = -1,

        /// <summary>
        /// 正常|1
        /// </summary>
        [Description("正常")]
        Normal = 1,

        /// <summary>
        /// 冻结|2
        /// </summary>
        [Description("冻结")]
        Freezed = 2,

        /// <summary>
        /// 锁定|3
        /// </summary>
        [Description("锁定")]
        Draft = 3,
    }
}
