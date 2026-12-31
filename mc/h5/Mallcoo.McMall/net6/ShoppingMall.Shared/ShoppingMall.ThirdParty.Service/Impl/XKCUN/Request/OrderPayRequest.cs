using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.XKCUN.Request
{
    /// <summary>
    /// 订单支付
    /// </summary>
    public class OrderPayRequest:BaseRequest
    {
        /// <summary>
        /// 订单编号
        /// </summary>
        public string order_no { get; set; }
    }
}
