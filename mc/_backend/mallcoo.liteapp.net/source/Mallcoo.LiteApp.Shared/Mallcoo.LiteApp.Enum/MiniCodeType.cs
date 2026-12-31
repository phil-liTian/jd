using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Enum
{
    /// <summary>
    /// 小程序码类型
    /// </summary>
    public enum MiniCodeType
    {
        /// <summary>
        /// 无意义
        /// </summary>
        [Description("无意义")]
        None = 0,

        /// <summary>
        /// 长期
        /// </summary>
        [Description("长期")]
        LongTerm = 1,

        /// <summary>
        /// 短期
        /// </summary>
        [Description("短期")]
        ShortTerm = 2
    }
}
