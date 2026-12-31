using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Enum
{
    /// <summary>
    /// 状态：0 所有状态，1：启用，2：未启用，3：删除，4：冻结
    /// </summary>
    public enum State
    {
        /// <summary>
        /// 无意义，防止未传值的时候序列化成错误的值
        /// </summary>
        [Description("无意义，防止未传值的时候序列化成错误的值")]
        None = 0,

        /// <summary>
        /// 启用
        /// </summary>
        [Description("启用")]
        Enable = 1,

        /// <summary>
        /// 未启用
        /// </summary>
        [Description("未启用")]
        NotEnable = 2,

        /// <summary>
        /// 删除状态，不支持查询
        /// </summary>
        [Description("删除")]
        Delete = 3,

        /// <summary>
        /// 冻结状态，只读属性
        /// </summary>
        [Description("冻结")]
        Frozen = 4
    }
}
