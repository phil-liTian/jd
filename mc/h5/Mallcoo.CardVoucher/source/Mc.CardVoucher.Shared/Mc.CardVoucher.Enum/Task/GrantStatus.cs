using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Enum
{
    /// <summary>
    /// 券冻结状态
    /// </summary>
    public enum GrantStatus : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 冻结中
        /// </summary>
        [Description("冻结中")]
        FrozenIn = 1,

        /// <summary>
        /// 解冻中
        /// </summary>
        [Description("解冻中")]
        Thawing = 2,

        /// <summary>
        /// 已解冻
        /// </summary>
        [Description("已解冻")]
        Normal = 3

    }
}
