using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Request
{

    /// <summary>
    /// 订单取消接口入参
    /// </summary>
    public class OrderCancelRequest
    {
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 交易单ID
        /// </summary>
        public long OrderTradeID { get; set; }
    }
}
