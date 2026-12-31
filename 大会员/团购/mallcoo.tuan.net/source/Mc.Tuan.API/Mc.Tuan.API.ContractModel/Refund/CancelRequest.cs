using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.Refund
{
    /// <summary>
    /// 取消退款请求
    /// </summary>
    public class CancelRequest : UserRequestBase
    {
        /// <summary>
        /// 订单详情号
        /// </summary>
        public string OrderItemId { get; set; }
    }
}
