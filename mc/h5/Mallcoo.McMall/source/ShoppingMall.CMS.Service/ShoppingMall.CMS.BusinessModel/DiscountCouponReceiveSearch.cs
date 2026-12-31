using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class DiscountCouponReceiveSearch
    {
        public long MallId { get; set; }
        /// <summary>
        /// 券名称
        /// </summary>
        public string CouponName { get; set; }
        /// <summary>
        /// 券编号
        /// </summary>
        public string CouponCode { get; set; }

        public int PageIndex { get; set; }

        public int PageSize { get; set; }
    }
}
