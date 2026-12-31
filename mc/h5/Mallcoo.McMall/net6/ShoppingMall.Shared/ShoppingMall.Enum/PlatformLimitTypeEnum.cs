using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 平台限制
    /// </summary>
    public enum PlatformLimitTypeEnum
    {
        /// <summary>
        /// 限制下单人手机号
        /// </summary>
        OrderUser = 1,

        /// <summary>
        /// 不限制
        /// </summary>
        AnyBody = 2,

    }
}
