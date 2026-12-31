using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.Enum
{
    /// <summary>
    /// 角色类型
    /// </summary>
    public enum RoleType
    {

        /// <summary>
        /// 通用角色
        /// </summary>
        [Description("通用角色")]
        Currency = 1,

        /// <summary>
        /// 集团角色
        /// </summary>
        [Description("集团角色")]
        MallGroup = 2,

        /// <summary>
        /// 商场角色
        /// </summary>
        [Description("商场角色")]
        Mall = 3
    }
}
