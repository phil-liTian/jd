using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum
{
    /// <summary>
    /// 微信消息类型
    /// </summary>
    [Flags]
    public enum WeixinMessageType
    {
        /// <summary>
        /// 文字|1
        /// </summary>
        Text = 0x1,

        /// <summary>
        /// 图片|2
        /// </summary>
        Image = 0x2,

        /// <summary>
        /// 语音|4
        /// </summary>
        Voice = 0x4,

        /// <summary>
        /// 视频|8
        /// </summary>
        Video = 0x8,

        /// <summary>
        /// 位置|16
        /// </summary>
        Location = 0x10
    }
}
