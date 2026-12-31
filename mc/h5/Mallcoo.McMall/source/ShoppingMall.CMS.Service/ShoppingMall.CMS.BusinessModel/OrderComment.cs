using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 订单评价
    /// </summary>
    public class OrderComment
    {
        public Order Order { get; set; }

        public List<OrderDetail> OrderDetails { get; set; }

        public List<Comment> Comments { get; set; }

        public OrderComment()
        {
            this.OrderDetails = new List<OrderDetail>();
            this.Comments = new List<Comment>();
        }
    }
}
