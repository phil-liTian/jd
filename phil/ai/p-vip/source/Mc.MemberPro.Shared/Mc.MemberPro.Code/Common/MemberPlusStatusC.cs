using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Code.Common
{
    /// <summary>
    /// 付费会员状态枚举_ShardServiceClient
    /// </summary>
    public enum MemberPlusStatusC
    {
        /// <summary>
        /// 从未 | 1
        /// </summary>
        [Description("从未")]
        Never = 1,

        /// <summary>
        /// 生效中 | 2
        /// </summary>
        [Description("生效中")]
        Take_Effect = 2,

        /// <summary>
        /// 已过期 | 3
        /// </summary>
        [Description("已过期")]
        Expire = 3,

        /// <summary>
        /// 已冻结 | 4
        /// </summary>
        [Description("已冻结")]
        Freeze = 4,

        /// <summary>
        /// 未生效 | 5
        /// </summary>
        [Description("未生效")]
        Un_Effect = 5,

        /// <summary>
        /// 已失效 | 6
        /// </summary>
        [Description("已失效")]
        Lost_Effect = 6,
    }
}
