using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum
{
    /// <summary>
    /// 自定义链接类型
    /// </summary>
    public enum CustomUrlType
    {
        /// <summary>
        /// 系统功能
        /// </summary>
        H5 = 1,
        /// <summary>
        /// 微信小程序
        /// </summary>
        WeChatMiniProgram = 2,
        /// <summary>
        /// 微信插件
        /// </summary>
        WeChatPlugin = 3,
        /// <summary>
        /// 支付宝小程序
        /// </summary>
        AliPayMiniProgram = 4,
        /// <summary>
        /// 支付宝插件
        /// </summary>
        AliPayPlugin = 5,
    }
}
