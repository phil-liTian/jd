using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class ShopReportDomain
    {
        public List<OrderStatusReport> OrderStatusReports { get; set; }

        public List<ProductReport> ProductReports { get; set; }

        public OrderReport OrderReport { get; set; }

        public OrderTradeReport OrderTradeReport { get; set; }

        public ShopReportDomain()
        {
            this.OrderStatusReports = new List<OrderStatusReport>();
            this.ProductReports = new List<ProductReport>();
        }
    }
}
