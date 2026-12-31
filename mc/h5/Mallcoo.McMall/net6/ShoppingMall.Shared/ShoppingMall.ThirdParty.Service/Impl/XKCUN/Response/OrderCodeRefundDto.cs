using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.XKCUN.Response
{
    /// <summary>
    /// 券码退款申请
    /// </summary>
    public class OrderCodeRefundDto
    {
        /// <summary>
        /// 订单编号
        /// </summary>
        public string order_no { get; set; }

        /// <summary>
        /// 退款编号
        /// </summary>
        public string refund_no { get; set; }

        /// <summary>
        /// 退款券码
        /// </summary>
        public List<string> refund_code { get; set; }
    }
}
