using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 券核销类型
    /// </summary>
    public enum CouponVerificationType : int
    {
        /// <summary>
        /// 商场核销
        /// </summary>
        MallVerification = 2,
        /// <summary>
        /// 商户核销
        /// </summary>
        ShopVerification = 3
    }
}
