using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 抖音后台强制退款功能
    /// </summary>
    public class RefundForceForTiktokRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 订单号
        /// </summary>
        public long OrderID { get; set; }
    }
}
