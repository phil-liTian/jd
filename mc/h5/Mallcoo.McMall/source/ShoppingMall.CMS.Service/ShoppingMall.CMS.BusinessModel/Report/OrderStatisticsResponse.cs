using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Report
{
    public class OrderStatisticsResponse
    {
        public long Count { get; set; }
        public List<OrderStatistics> PageList { get; set; }

        public OrderStatistics TotalData { get; set; }

        public OrderStatisticsResponse()
        {
            PageList = new List<OrderStatistics>();
            TotalData = new OrderStatistics();
        }
    }
}
