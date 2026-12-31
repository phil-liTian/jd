using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.Common
{
    /// <summary>
    /// 数据状态
    /// </summary>
    public enum Status
    {   /// <summary>
        /// 正常|1
        /// </summary>
        [Description("正常")]
        Normal = 1,
        /// <summary>
        /// 删除|-1
        /// </summary>
        [Description("删除")]
        Delete = -1,
        /// <summary>
        /// 冻结|0
        /// </summary>
        [Description("冻结")]
        Freezed = 0
    }
}
