using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Park.Enum
{
    /// <summary>
    /// 导出状态
    /// </summary>
    public enum ExportStatus
    {
        /// <summary>
        /// 未知状态，用于查询取全状态
        /// </summary>
        NotExport = -1,

        /// <summary>
        /// 准备导出
        /// </summary>
        PrepareExport = 0,

        /// <summary>
        /// 正在导出
        /// </summary>
        Exporting = 1,

        /// <summary>
        /// 导出失败
        /// </summary>
        ExportedFail = 2,

        /// <summary>
        /// 导出成功
        /// </summary>
        ExportedSuccess = 3,

        /// <summary>
        /// 已过期
        /// </summary>
        OutDate = 4,
    }
}
