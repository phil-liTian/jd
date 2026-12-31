using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 商品电子券类型，用户标识是商家券商品，还是商场券商品
    /// </summary>
    public enum ProductCouponType:int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 商场券
        /// </summary>
        [Description("商场券")]
        MallCoupon = 1,

        /// <summary>
        /// 商家券
        /// </summary>
        [Description("商家券")]
        ShopCoupon = 2,
    }

}
