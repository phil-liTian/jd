using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Model.RMIS
{
    /// <summary>
    /// 订单支付状态
    /// </summary>
    public enum PayState
    {
        /// <summary>
        /// 未支付 | 0
        /// </summary>
        UnPay = 0,

        /// <summary>
        /// 已支付 | 1
        /// </summary>
        Pay = 1,

        /// <summary>
        /// 部分支付 | 2
        /// </summary>
        PartialPay = 2,

        /// <summary>
        /// 已全部付款 | 3
        /// </summary>
        FullPay = 3,

    }
}
