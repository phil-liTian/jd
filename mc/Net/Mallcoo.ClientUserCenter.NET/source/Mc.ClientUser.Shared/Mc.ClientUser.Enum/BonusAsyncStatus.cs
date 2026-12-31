using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// 积分异步处理状态
    /// </summary>
    public enum BonusAsyncStatus
    {
        /// <summary>
        /// 未设置|0
        /// </summary>
        [Description("未设置")]
        None = 0,
        /// <summary>
        /// 成功|-1
        /// </summary>
        [Description("成功")]
        Sucess = 1,
        /// <summary>
        /// 待处理|2
        /// </summary>
        [Description("待处理")]
        Wait = 2,
        /// <summary>
        /// 处理中|3
        /// </summary>
        [Description("处理中")]
        Processing = 3,
        /// <summary>
        /// 失败|4
        /// </summary>
        [Description("失败")]
        Fail = 4
    }
}
