using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum
{
    /// <summary>
    /// 影院配置类型(访问自己接口|0,访问webView|1,第三方接口|2)
    /// add by tangnie 2014.1.7
    /// </summary>
    public enum MovieCinemaType
    {
        /// <summary>
        /// 访问自己接口|0
        /// </summary>
        MySelf = 0,

        /// <summary>
        /// 访问webView|1
        /// </summary>
        WebView = 1,

        /// <summary>
        /// 第三方售票接口|2
        /// </summary>
        Sale = 2,
    }
}
