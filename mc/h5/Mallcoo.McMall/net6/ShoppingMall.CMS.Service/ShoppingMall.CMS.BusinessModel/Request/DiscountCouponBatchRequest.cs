using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Request
{
    /// <summary>
    /// 优惠券活动批量操作
    /// </summary>
    public class DiscountCouponBatchRequest
    {
        /// <summary>
        /// 商场iD
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 活动ID集合
        /// </summary>
        public List<long> ActIDList { get; set; }
    }
}
