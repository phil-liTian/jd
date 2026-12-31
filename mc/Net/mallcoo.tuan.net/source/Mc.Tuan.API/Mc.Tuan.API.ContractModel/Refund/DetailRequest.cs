using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.Refund
{
    /// <summary>
    /// 退款订单请求
    /// </summary>
    public class DetailRequest : UserRequestBase
    {
        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderId { get; set; }
        /// <summary>
        /// 订单详情号
        /// </summary>
        public string OrderItemId { get; set; }
    }
}
