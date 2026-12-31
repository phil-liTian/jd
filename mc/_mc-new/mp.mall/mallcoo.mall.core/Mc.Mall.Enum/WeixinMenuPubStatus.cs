using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum
{
    /// <summary>
    /// 微信菜单发布状态
    /// </summary>
    public enum WeixinMenuPubStatus
    {
        /// <summary>
        /// 未发布|0
        /// </summary>
        [Description("未发布")]
        Normal = 0,

        /// <summary>
        /// 使用中|1
        /// </summary>
        [Description("使用中")]
        Using = 1,

        /// <summary>
        /// 已过期|2
        /// </summary>
        [Description("已过期")]
        Expired = 2,
    }
}
