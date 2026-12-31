using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Enum
{
    /// <summary>
    /// 属性类型
    /// </summary>
    [Description("属性类型")]
    public enum AttributeType:int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("")]
        None = 0,

        /// <summary>
        /// 代发
        /// </summary>
        [Description("代发")]
        Representative = 1,

        /// <summary>
        /// 计费
        /// </summary>
        [Description("计费")]
        Charging=2,
    }
}
