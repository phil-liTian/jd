using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 拼团活动 限制类型
    /// </summary>
    public enum GroupLimitType
    {
        /// <summary>
        /// 无限制
        /// </summary>
        [Description("无限制")]
        None=0,

        /// <summary>
        /// 新会员专享
        /// </summary>
        [Description("新会员专享")]
        NewMember=1,
    }
}
