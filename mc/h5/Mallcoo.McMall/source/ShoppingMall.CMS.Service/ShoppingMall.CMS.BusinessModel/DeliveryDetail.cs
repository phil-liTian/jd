using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class DeliveryDetail
    {
        public OrderRoot OrderRoot { get; set; }

        public DeliveryCoupon DeliveryCoupon { get; set; }
    }
}
