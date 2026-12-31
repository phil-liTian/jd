using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MallService.Code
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
        /// 冻结或禁用|0
        /// </summary>
        [Description("禁用")]
        Freezed = 0,

        /// <summary>
        /// 正常或启用|1
        /// </summary>
        [Description("启用")]
        Normal = 1,
    }
}
