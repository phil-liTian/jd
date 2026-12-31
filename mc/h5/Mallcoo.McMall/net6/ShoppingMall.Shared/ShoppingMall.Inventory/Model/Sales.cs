using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Inventory.Model
{
    /// <summary>
    /// 销售
    /// </summary>
    public class Sales
    {
        /// <summary>
        /// 商品销售编码
        /// </summary>
        public string SkuCode { get; set; }

        /// <summary>
        /// 购买数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 价格(积分支付时是积分)
        /// </summary>
        public decimal Price { get; set; }
    }
}
