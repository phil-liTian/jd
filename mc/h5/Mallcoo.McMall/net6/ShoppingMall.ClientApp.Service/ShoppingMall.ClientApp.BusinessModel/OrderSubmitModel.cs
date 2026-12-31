using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel
{
    /// <summary>
    /// ordersubmit 接口返回model
    /// </summary>
    public class OrderSubmitModel
    {

        /// <summary>
        ///订单
        /// </summary>
        public Order Order { get; set; }

        /// <summary>
        /// 交易单
        /// </summary>
        public OrderTrade OrderTrade { get; set; }

    }
}
