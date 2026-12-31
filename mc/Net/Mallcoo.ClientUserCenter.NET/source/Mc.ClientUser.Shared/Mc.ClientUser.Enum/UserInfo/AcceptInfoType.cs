using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// 接受信息方式
    /// </summary>
    public enum AcceptInfoType
    {
        /// <summary>
        /// 邮件
        /// </summary>
        Email=0,
        /// <summary>
        /// 邮递
        /// </summary>
        Post=1,
        /// <summary>
        /// 短信
        /// </summary>
        Message=2,
        /// <summary>
        /// 微信
        /// </summary>
        Wechat=3
    }
}
