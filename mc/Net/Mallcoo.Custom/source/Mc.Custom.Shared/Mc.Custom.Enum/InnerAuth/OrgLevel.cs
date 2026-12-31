using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.InnerAuth
{
    /// <summary>
    /// 组织层级
    /// </summary>
    public enum OrgLevel
    {
        /// <summary>
        /// 未知
        /// </summary>
        [Description("")]
        Unknow = 0,

        /// <summary>
        /// 商场
        /// </summary>
        [Description("商场")]
        Mall = 1,

        /// <summary>
        /// 集团
        /// </summary>
        [Description("集团")]
        Group = 2,
    }
}
