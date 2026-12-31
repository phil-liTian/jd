using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.XKCUN.Request
{
    /// <summary>
    /// 查询订单券码  
    /// </summary>
    public class GetOrderCodeRequest:BaseRequest
    {
        /// <summary>
        /// 订单编号
        /// </summary>
        public string order_no { get; set; }
    }
}
