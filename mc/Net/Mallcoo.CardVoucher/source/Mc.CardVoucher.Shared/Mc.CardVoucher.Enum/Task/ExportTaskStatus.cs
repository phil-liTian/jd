using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Enum
{
    /// <summary>
    /// 导出状态
    /// </summary>
    [Description("导出状态")]
    public enum ExportTaskStatus
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 排队中
        /// </summary>
        [Description("排队中")]
        Queue = 1,

        /// <summary>
        /// 导出中
        /// </summary>
        [Description("导出中")]
        ExportIn = 2,

        /// <summary>
        /// 导出成功
        /// </summary>
        [Description("导出成功")]
        ExportSuccess = 3,

        /// <summary>
        /// 失败
        /// </summary>
        [Description("失败")]
        Failure = 4,

        /// <summary>
        /// 已失效
        /// </summary>
        [Description("已失效")]
        Expired = 5,
    }
}
