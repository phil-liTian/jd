using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel
{
    /// <summary>
    /// 订单多表连接查询实体
    /// </summary>
    public class OrderJoinBModel
    {
        /// <summary>
        /// 订单交易表
        /// </summary>
        public OrderTrade OrderTrade { get; set; }

        /// <summary>
        /// 订单交易表集合
        /// </summary>
        public List<OrderTrade> OrderTradeList { get; set; }
        
        /// <summary>
        /// 订单表集合
        /// </summary>
        public List<Order> OrderList { get; set; }

        /// <summary>
        /// 订单详细表集合
        /// </summary>
        public List<OrderDetail> OrderDetailList { get; set; }

    }
}
