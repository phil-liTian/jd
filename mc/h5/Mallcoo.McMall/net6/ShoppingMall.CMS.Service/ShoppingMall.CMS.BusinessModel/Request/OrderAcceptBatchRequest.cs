using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Request
{
    /// <summary>
    /// 批量受理
    /// </summary>
    public class OrderAcceptBatchRequest
    {
        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 订单id集合
        /// </summary>
        public List<long> OrderIDs { get; set; }
    }
}
