using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Report
{
    public class OrderStatisticsRequest
    {
        public long mallId { get; set; }

        /// <summary>
        /// 1：7天内;2:30天内;3:自然月;4 自然日；5 自定义时间(限制30天)
        /// </summary>
        public int TimeType { get; set; }

       /// <summary>
       /// 起始时间
       /// </summary>
        public DateTime? orderDate { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? completeDate { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        public OrderStatus orderStatus { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long shopId { get; set; }

        public int pageIndex { get; set; }

        public int pageSize { get; set; }

        public OrderStatisticsRequest() {
            pageIndex = 1;
            pageSize = 20;
        }
    }
}
