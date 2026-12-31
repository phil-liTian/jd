using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum
{
    /// <summary>
    /// 操作类别（系统功能|1，自定义链接|2，扫码|3，地区选择|4）
    /// </summary>
    public enum OperationType
    {
        /// <summary>
        /// 系统功能 | 1
        /// </summary>
        SystemOperation = 1,

        /// <summary>
        /// 自定义链接 | 2
        /// </summary>
        CustomLink = 2,

        /// <summary>
        /// 扫码 | 3
        /// </summary>
        ScanQR = 3,

        /// <summary>
        /// 地区选择 | 4
        /// </summary>
        AreaSelect = 4
    }
}
