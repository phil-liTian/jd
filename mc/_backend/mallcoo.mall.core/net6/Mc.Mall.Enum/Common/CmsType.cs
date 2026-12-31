using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum
{
    /// <summary>
    /// 系统功能内容类型
    /// 目前仅系统功能或自定义链接
    /// </summary>
    public enum CmsType
    {
        /// <summary>
        /// 系统功能
        /// </summary>
        Sysfunc = 1,
        /// <summary>
        /// 自定义链接
        /// </summary>
        CustomUrl = 2,
        /// <summary>
        /// 小程序跳转
        /// </summary>
        Miniprogram = 3,
        /// <summary>
        /// 小程序插件
        /// </summary>
        PluginUnit = 4,
        /// <summary>
        /// 自定义链接（新）
        /// </summary>
        NewCustomUrl = 6,
    }
}
