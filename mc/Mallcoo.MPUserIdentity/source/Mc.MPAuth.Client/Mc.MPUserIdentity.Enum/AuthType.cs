using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;

namespace Mc.MPUserIdentity.Enum
{
    /// <summary>
    /// 认证配置类型（扩展时采用位运算枚举类型扩展值）
    /// </summary>
    public enum AuthType
    {
        /// <summary>
        /// 无
        /// </summary>
        [Description("无")]
        None = 0,
        /// <summary>
        /// 手机验证码
        /// </summary>
        [Description("手机验证码")]
        Mobile = 1,
        /// <summary>
        /// 动态口令
        /// </summary>
        [Description("动态口令")]
        GoogleAuth = 2
    }
}