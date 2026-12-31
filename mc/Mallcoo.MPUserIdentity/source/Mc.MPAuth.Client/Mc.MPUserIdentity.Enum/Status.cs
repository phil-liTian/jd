using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.Enum
{
    /// <summary>
    /// 状态
    /// </summary>
    public enum Status
    {
        /// <summary>
        /// 删除|-1
        /// </summary>
        [Description("删除")]
        Deleted = -1,

        /// <summary>
        /// 冻结|0
        /// </summary>
        [Description("冻结")]
        Freezed = 0,

        /// <summary>
        /// 正常|1
        /// </summary>
        [Description("正常")]
        Normal = 1,

        /// <summary>
        /// 过期|2
        /// </summary>
        [Description("过期")]
        Expired = 2
    }
}
