using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ChengQuan.Request
{
    /// <summary>
    /// 订单查询
    /// </summary>
    public class CQGetOrderRequest : CQBaseRequest
    {
        /// <summary>
        /// 商户提交的订单号，最长32位(商户保证其唯一性)
        /// </summary>
        public string order_no { get; set; }

        /// <summary>
        /// 版本号
        /// </summary>
        public string version { get; set; } = "1.0";
    }
}
