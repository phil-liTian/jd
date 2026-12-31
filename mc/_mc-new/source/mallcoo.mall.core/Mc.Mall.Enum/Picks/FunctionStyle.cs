using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum
{
    /// <summary>
    /// 功能样式
    /// </summary>
    public enum FunctionStyle
    {
        /// <summary>
        /// 一级 多行结构
        /// </summary>
        OneLevel_NRows = 1,
        /// <summary>
        /// 两级 左右结构 （第二级是多行结构）
        /// </summary>
        TwoLevel_LeftRight = 2,
        /// <summary>
        /// 两级 上下结构 （第二级是左右结构）
        /// </summary>
        TwoLevel_UpDown = 3
    }
}
