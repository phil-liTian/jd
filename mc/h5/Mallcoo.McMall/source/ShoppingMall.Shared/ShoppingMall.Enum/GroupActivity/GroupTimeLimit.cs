using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 品牌新会员 开卡时间限制
    /// </summary>
    public enum GroupTimeLimit
    {
        /// <summary>
        /// 按多少天以内开卡可参与
        /// </summary>
        [Description("按多少天以内开卡可参与")]
        Day = 1,

        /// <summary>
        /// 活动期间内开卡参与
        /// </summary>
        [Description("活动期间内开卡参与")]
        Activity = 2

    }
}
