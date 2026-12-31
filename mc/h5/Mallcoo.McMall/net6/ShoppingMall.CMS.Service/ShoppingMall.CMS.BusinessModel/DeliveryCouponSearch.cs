using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class DeliveryCouponSearch
    {
        public long MallID { get; set; }

        public long ShopID { get; set; }

        public DateTime? StartTime { get; set; }

        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 用户手机号
        /// </summary>
        public string Mobile { get; set; }

        public int Status { get; set; }

        public string OrderNo { get; set; }

        public string SVCode { get; set; }

        public int PageIndex { get; set; }

        public int PageSize { get; set; }

        public long UserId { get; set; }

        public DeliveryCouponSearch()
        {
            this.PageSize = 10;
        }
    }
}
