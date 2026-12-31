using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 分销客户来源
    /// </summary>
    public enum DisCustomerSource
    {
        /// <summary>
        /// 未选择
        /// </summary>
        None=0,
        /// <summary>
        ///网站|3
        /// </summary>
        [Description("网站")]
        Web = 3,

        /// <summary>
        /// 微信小程序| 11
        /// </summary>
        [Description("微信小程序")]
        MiniWeixin = 11,
    }
}
