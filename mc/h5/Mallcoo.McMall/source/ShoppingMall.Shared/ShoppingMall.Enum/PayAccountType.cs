using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 支付账号类型
    /// </summary>
    public enum PayAccountType
    {

        /// <summary>
        /// 无意义
        /// </summary>
        None=0,

        /// <summary>
        /// 平台账户
        /// </summary>
        Platform=1,

        /// <summary>
        /// 单商户
        /// </summary>
        SingleShop =2,
    }
}
