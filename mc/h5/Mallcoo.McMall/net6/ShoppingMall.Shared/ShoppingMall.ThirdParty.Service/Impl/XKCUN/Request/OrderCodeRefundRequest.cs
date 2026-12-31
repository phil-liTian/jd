using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.XKCUN.Request
{
    /// <summary>
    /// 券码退款申请
    /// </summary>
    public class OrderCodeRefundRequest:BaseRequest
    {
        /// <summary>
        /// 订单编号
        /// </summary>
        public string order_no { get; set; }

        /// <summary>
        /// 券码
        /// </summary>
        public string code { get; set; }

        /// <summary>
        /// 退款描述
        /// </summary>
        public string problem_desc { get; set; }    
    }
}
