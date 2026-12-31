using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Enum
{
    /// <summary>
    /// 券投放主体类型
    /// </summary>
    [Description("券投放主体类型")]
    public enum PutInLevelType : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("")]
        None = 0,

        /// <summary>
        /// 商场 | 1
        /// </summary>
        [Description("商场")]
        Mall = 1,

        /// <summary>
        /// 集团 | 2
        /// </summary>
        [Description("集团")]
        Group = 2,

        /// <summary>
        /// 商家 | 3
        /// </summary>
        [Description("商家")]
        Shop = 3,
    }
}
