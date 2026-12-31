using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Inventory.Model
{
    /// <summary>
    /// 销售单类别
    /// </summary>
    public enum SaleType
    {
        /// <summary>
        /// 销售
        /// </summary>
        SA = 1,
        /// <summary>
        /// 退货（非原单）
        /// </summary>
        SR = 2,
        /// <summary>
        /// 退货（原单）
        /// </summary>
        VI = 3,
    }
}
