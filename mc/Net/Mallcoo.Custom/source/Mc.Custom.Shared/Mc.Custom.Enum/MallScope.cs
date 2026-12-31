using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum
{
    /// <summary>
    /// 所属
    /// </summary>
    public enum MallScopeName
    {
        /// <summary>
        /// 绿地 | 0
        /// </summary>
        [Description("绿地")]
        LD = 0,

        /// <summary>
        /// 新天地 | 1
        /// </summary>
        [Description("新天地")]
        XTD = 1,

        /// <summary>
        /// 中洲湾 | 2
        /// </summary>
        [Description("中洲湾")]
        ZZW = 2,

        /// <summary>
        /// 星河 |3
        /// </summary>
        [Description("星河")]
        Xinghe = 3,

        /// <summary>
        /// 新天地 | 4
        /// </summary>
        [Description("新天地V2")]
        XTD_V2 = 4,

        /// <summary>
        /// 其他 | 999
        /// </summary>
        [Description("其他")]
        Other = 999,
    }
}
