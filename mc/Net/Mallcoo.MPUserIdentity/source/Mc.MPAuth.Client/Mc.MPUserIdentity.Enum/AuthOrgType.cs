using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;

namespace Mc.MPUserIdentity.Enum
{
    /// <summary>
    /// 认证配置类型
    /// </summary>
    public enum AuthOrgType
    {
        /// <summary>
        /// 集团商场
        /// </summary>
        [Description("集团商场用户")]
        Group = 1,
        /// <summary>
        /// 单商场
        /// </summary>
        [Description("单商场用户")]
        Mall = 2,
        /// <summary>
        /// 单商家
        /// </summary>
        [Description("单商家用户")]
        Shop = 3,
    }
}