using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Enum
{
    /// <summary>
    /// 参与资格权益类型枚举
    /// </summary>
    public enum JoinRightType
    {
        /// <summary>
        /// 未指定
        /// </summary>
        [Description("未指定")]
        None =0,

        /// <summary>
        /// 优惠 | 33
        /// </summary>
        [Description("优惠")]
        Promotion = 33,

        /// <summary>
        /// 活动 | 43
        /// </summary>
        [Description("活动")]
        Activity = 43,

        /// <summary>
        /// 团购 | 23
        /// </summary>
        [Description("团购")]
        Tuan = 23,
    }
}
