using Mall.Entity;
using ShoppingMall.CMS.BusinessModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShoppingMall.CMS.WebSite
{
    /// <summary>
    ///  订单视图模型
    /// </summary>
    public class OrdersModel
    {
        /// <summary>
        /// 订单领域
        /// </summary>
        public OrderDomain OrderDomain { get; set; }

        /// <summary>
        /// 用户
        /// </summary>
        public List<User> Users { get; set; }


        /// <summary>
        /// 分页信息
        /// </summary>
        public string Page { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public OrdersModel()
        {
            this.OrderDomain = new OrderDomain();
            this.Users = new List<User>();
        }
    }
}