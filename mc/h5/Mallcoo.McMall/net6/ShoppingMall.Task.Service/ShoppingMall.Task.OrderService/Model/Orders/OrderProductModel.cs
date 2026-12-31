using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.Model.Orders
{
    /// <summary>
    /// 订单商品Model
    /// </summary>
    public class OrderProductModel
    {
        /// <summary>
        /// 购买商品
        /// </summary>
        public Product Product { get; set; }

        /// <summary>
        /// 购买商品规格
        /// </summary>
        public ProductSpec ProductSpec { get; set; }

        /// <summary>
        /// 购买商品规格价格
        /// </summary>
        public ProductSpecExpenses ProductSpecExpenses { get; set; }

        /// <summary>
        /// 购买数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 商品优惠金额
        /// </summary>
        public decimal PromotionPrice { get; set; }
    }
}
