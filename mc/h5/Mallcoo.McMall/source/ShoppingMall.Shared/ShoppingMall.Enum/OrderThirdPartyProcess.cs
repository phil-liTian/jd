using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 订单提交时调用第三方接口的流程
    /// </summary>
    public enum OrderThirdPartyProcess
    {
        /// <summary>
        /// 未调用或调用未成功 | 1
        /// </summary>
        NoCall = 1,
        /// <summary>
        /// 锁定库存 | 2
        /// </summary>
        Reservation = 2
    }
}
