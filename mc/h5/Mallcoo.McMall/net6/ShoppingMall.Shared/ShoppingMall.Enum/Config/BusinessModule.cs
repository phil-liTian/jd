using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Config
{
    /// <summary>
    /// 业务模块
    /// </summary>
    public enum BusinessModule
    {
        /// <summary>
        /// 商户模块
        /// </summary>
        [Description("商户模块")]
        ShopModule = 10,

        /// <summary>
        /// 商品模块
        /// </summary>
        [Description("商品模块")]
        ProductModule = 20,

        /// <summary>
        /// 订单模块
        /// </summary>
        [Description("订单模块")]
        OrderModule = 30,
    }
}
