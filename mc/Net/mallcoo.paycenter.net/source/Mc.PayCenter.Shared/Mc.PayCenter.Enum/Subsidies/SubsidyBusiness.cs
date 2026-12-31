using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 补差业务枚举
    /// </summary>
    public enum SubsidyBusiness
    {
        /// <summary>
        /// none
        /// </summary>
        [Description("none")]
        None = 0,

        /// <summary>
        /// 微信券
        /// </summary>
        [Description("微信券")]
        WechatCoupon = 1,

        /// <summary>
        /// 电商 
        /// </summary>
        [Description("电商")]
        Shopping = 3,

        /// <summary>
        /// 买单
        /// </summary>
        [Description("买单")]
        PayBill = 4,
    }
}
