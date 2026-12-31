using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum
{
    /// <summary>
    /// 导出状态
    /// </summary>
    public enum ExportStatus
    {
        /// <summary>
        /// 导出中
        /// </summary>
        [Description("导出中")]
        Exporting = 0,
        /// <summary>
        /// 导出成功
        /// </summary>
        [Description("导出成功")]
        ExportSuccess = 1,
        /// <summary>
        /// 导出失败
        /// </summary>
        [Description("导出失败")]
        ExportFail = -1,
    }
}
