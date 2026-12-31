using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// 处理状态
    /// </summary>
    public enum ProcessState
    {
        /// <summary>
        /// 不存在
        /// </summary>
        [Description("不存在")]
        NotExis = 0,
        /// <summary>
        /// 处理中
        /// </summary>
        [Description("处理中")]
        Processing = 1,
        /// <summary>
        /// 成功
        /// </summary>
        [Description("成功")]
        Success = 2,
        /// <summary>
        /// 失败
        /// </summary>
        [Description("失败")]
        Fail = 3,
        /// <summary>
        /// 未处理
        /// </summary>
        [Description("未处理")]
        NotProcess=4
    }
}
