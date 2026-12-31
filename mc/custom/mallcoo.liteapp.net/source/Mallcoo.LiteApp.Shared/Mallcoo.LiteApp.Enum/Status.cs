using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Enum
{
    /// <summary>
    /// 状态
    /// </summary>
    public enum Status
    {
        /// <summary>
        /// 删除|-1
        /// </summary>
        [System.ComponentModel.Description("删除")]
        Deleted = -1,

        /// <summary>
        /// 冻结|0
        /// </summary>
        [System.ComponentModel.Description("冻结")]
        Freezed = 0,

        /// <summary>
        /// 正常|1
        /// </summary>
        [System.ComponentModel.Description("正常")]
        Normal = 1

    }
}
