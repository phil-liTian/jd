using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum.PQRCode
{
    /// <summary>
    /// 打开方式
    /// </summary>
    public enum OpenModeType

    {
        /// <summary>
        /// 扫码接收微信消息
        /// </summary>
        [Description("扫码接收微信消息")]
        Message = 0,

        /// <summary>
        /// 扫码打开小程序
        /// </summary>
        [Description("扫码打开小程序")]
        MiniProgram = 1,
    }
}
