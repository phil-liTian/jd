using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// 手机验证状态
    /// </summary>
    public enum AuthStatus
    {
        /// <summary>
        /// 已验证
        /// </summary>
        [Description("已验证")]
        Authenticated =1,
        /// <summary>
        /// 待验证
        /// </summary>
        [Description("待验证")]
        UnAuthenticate =0,
    }
}
