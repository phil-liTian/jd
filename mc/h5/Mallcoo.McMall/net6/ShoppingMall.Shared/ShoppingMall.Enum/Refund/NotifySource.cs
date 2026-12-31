using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    ///通知方
    /// </summary>
    public enum NotifySource
    {
        /// <summary>
        /// None
        /// </summary>
        [Description("None")]
        None = 0,
        /// <summary>
        /// 积分商城|1
        /// </summary>
        [Description("积分商城")]
        ShoppingMall = 1,

        /// <summary>
        /// 支付中心
        /// </summary>
        [Description("支付中心")]
        PayCenter = 2
    }
}
