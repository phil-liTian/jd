using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Enum
{
    /// <summary>
    /// 价格规格有效期类别
    /// </summary>
    public enum IndateType
    {
        /// <summary>
        /// 无意义 | 0
        /// </summary>
        [Description("")]
        None = 0,

        /// <summary>
        /// 相对有效期 | 1
        /// </summary>
        [Description("相对有效期")]
        RelativeCycle = 1,

        /// <summary>
        /// 固定有效期 | 2
        /// </summary>
        [Description("固定有效期")]
        Fixed = 2,
    }
}
