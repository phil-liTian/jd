using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 支付状态
    /// </summary>
    public enum OrderPayStatus
    {
        /// <summary>
        /// 未支付|1
        /// </summary>
        Unpay = 1,

        /// <summary>
        /// 已支付|2
        /// </summary>
        Payed = 2,

        ///// <summary>
        ///// 申请退款中|3
        ///// </summary>
        //Refunding = 3,

        ///// <summary>
        ///// 退款已审核|4
        ///// </summary>
        //RefundAudited = 4,

        ///// <summary>
        ///// 已退款（退款成功）|5
        ///// </summary>
        //RefundSuccess = 5,
    }
}
