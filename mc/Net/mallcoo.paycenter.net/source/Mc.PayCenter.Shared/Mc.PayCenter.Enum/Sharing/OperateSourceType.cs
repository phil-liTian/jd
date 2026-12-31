using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 操作来源
    /// </summary>
    public enum OperateSourceType
    {
        /// <summary>
        /// 无意义数据 防止转换失败
        /// </summary>
        [Description("")]
        None = 0,

        /// <summary>
        /// 手动添加
        /// </summary>
        [Description("手动添加")]
        Manual = 1,
        /// <summary>
        /// 自动添加
        /// </summary>
        [Description("自动添加")]
        Auto = 2

    }
}
