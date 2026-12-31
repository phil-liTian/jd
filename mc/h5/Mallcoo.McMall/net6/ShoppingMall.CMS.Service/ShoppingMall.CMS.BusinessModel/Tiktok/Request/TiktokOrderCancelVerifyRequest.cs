using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Tiktok.Request
{
    /// <summary>
    /// 抖音订单撤销核销
    /// </summary>
    public class TiktokOrderCancelVerifyRequest
    {
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }
    }
}
