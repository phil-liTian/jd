using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Enum
{
    /// <summary>
    /// 付费会员操作类型
    /// </summary>
    public enum MemberPlusOperateType
    {
        /// <summary>
        /// 无意义，防止序列化出错 | 0
        /// </summary>
        [Description("")]
        None = 0,

        /// <summary>
        /// 初次购买 | 1
        /// </summary>
        [Description("初次购买")]
        Pay = 1,

        /// <summary>
        /// 续费 | 2
        /// </summary>
        [Description("续费")]
        Renew = 2,

        /// <summary>
        /// 冻结 | 3
        /// </summary>
        [Description("冻结")]
        Freeze = 3,

        /// <summary>
        /// 解冻 | 4
        /// </summary>
        [Description("恢复")]
        UnFreeze = 4,

        /// <summary>
        /// 过期 | 5
        /// </summary>
        [Description("过期")]
        Expire = 5,

        /// <summary>
        /// 激活 | 6
        /// </summary>
        [Description("激活")]
        Activate = 6,

        /// <summary>
        /// 即将过期 | 7
        /// </summary>
        [Description("即将过期")]
        BeAboutToExpire = 7,

        /// <summary>
        /// 变更卡级 | 8
        /// </summary>
        [Description("变更卡级")]
        ExchangeCardLevel =8,

        /// <summary>
        /// 未生效 | 9
        /// </summary>
        [Description("未生效")]
        UnEffect = 9,

        /// <summary>
        /// 已失效 | 10
        /// </summary>
        [Description("已失效")]
        LostEffect = 10,

    }
}
