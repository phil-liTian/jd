using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Enum
{
    /// <summary>
    /// 小程序二维码类型
    /// </summary>
    public enum QrCodeType
    {
        [Description]
        none = 0,

        /// <summary>
        /// 正式版
        /// </summary>
        [Description("正式版")]
        Normal = 1,

        /// <summary>
        /// 体验版
        /// </summary>
        [Description("体验版")]
        experience=2,
    }
}
