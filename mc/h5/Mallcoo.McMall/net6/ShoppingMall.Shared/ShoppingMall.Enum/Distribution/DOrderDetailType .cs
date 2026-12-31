using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 分销订单明细类型
    /// </summary>
    public enum DOrderDetailType
    {
        /// <summary>
        /// 未选择
        /// </summary>
        None=0,

        /// <summary>
        /// 下单
        /// </summary>
        Order = 1,

        /// <summary>
        /// 退单
        /// </summary>
        Refund=2
    }
}
