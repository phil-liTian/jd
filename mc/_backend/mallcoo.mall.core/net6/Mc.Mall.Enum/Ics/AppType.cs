using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum.Ics
{
    public enum AppType
    {
        /// <summary>
        /// 小程序客服 | 1
        /// </summary>
        [Description("小程序客服")]
        WeApp = 1,

        /// <summary>
        /// 猫管家客服 | 2
        /// </summary>
        [Description("猫管家客服")]
        Mall_Manager = 2,

        /// <summary>
        /// 电商客服 | 3
        /// </summary>
        [Description("电商客服")]
        OnlineRetailer = 3,
    }
}
