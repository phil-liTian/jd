using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum
{
    /// <summary>
    /// 用户类型
    /// </summary>
    public enum UserType
    {
        /// <summary>
        /// C端用户 | 1
        /// </summary>
        [Description("C端用户")]
        ViewUser =1,

        /// <summary>
        /// 后台用户 | 2
        /// </summary>
        [Description("后台用户")]
        MPUser = 2
    }
}
