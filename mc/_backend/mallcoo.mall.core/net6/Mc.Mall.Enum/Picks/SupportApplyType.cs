using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum
{
    /// <summary>
    /// 支持的应用类型
    /// </summary>
    public enum SupportApplyType:int
    {
        /// <summary>
        /// 微信小程序
        /// </summary>
        WeixinMini = 1,
        /// <summary>
        /// 支付宝小程序
        /// </summary>
        AliPayMini = 2,
    }
}
