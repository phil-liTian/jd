using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// 客服台积分渠道
    /// </summary>
    public enum CsTicketBonusSource
    {
        /// <summary>
        /// 后台
        /// </summary>
        [Description("后台录入")]
        MallBackstage = 1,
        /// <summary>
        /// 猫管家
        /// </summary>
        [Description("猫管家录入")]
        MallHousekeeper = 2,
        /// <summary>
        /// 项目定制
        /// </summary>
        [Description("项目定制录入")]
        MallProjectCustomized = 3
    }
}
