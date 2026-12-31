using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Custom
{
    /// <summary>
    /// 活动上下线状态
    /// </summary>
    [Description("活动上下线状态")]
    public enum TastingActOnlineState
    {
        /// <summary>
        /// 无意义 | 0
        /// </summary>
        [Description("")]
        None = 0,

        /// <summary>
        /// 上线 | 1
        /// </summary>
        [Description("上线")]
        Online = 1,

        /// <summary>
        /// 下线 | 2
        /// </summary>
        [Description("下线")]
        Offline = 2,
    }
}
