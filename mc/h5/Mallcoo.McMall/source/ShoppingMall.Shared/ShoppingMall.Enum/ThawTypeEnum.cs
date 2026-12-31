using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 卡券类商品解冻时效 类型
    /// </summary>
    public enum ThawTypeEnum
    {
        /// <summary>
        /// 订单交易成功后
        /// </summary>
        OrderComplete = 1,

        /// <summary>
        /// 券核销
        /// </summary>
        CouponVerify = 2,
    }
}
