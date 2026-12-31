using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Custom
{
    /// <summary>
    /// 商品销售量记录类型
    /// </summary>
    public enum SaleType
    {
        /// <summary>
        /// 下单新增
        /// </summary>
        Order=10,

        /// <summary>
        /// 售后减少
        /// </summary>
        Refund = 20,

        /// <summary>
        /// 寄送减少
        /// </summary>
        Send=30,
    }
}
