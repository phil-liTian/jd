using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShoppingMall.ClientApp.Service.HostWeb.Models.Order
{
    public class OrderApiRequest
    {
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        public long OrderID { get; set; }

        public long OrderDetailID { get; set; }

        public int Quantity { get; set; }
    }
}