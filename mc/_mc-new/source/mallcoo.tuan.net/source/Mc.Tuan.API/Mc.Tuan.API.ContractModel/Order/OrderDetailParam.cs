using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.Order
{
    /// <summary>
    /// 团购明细参数
    /// </summary>
    public class OrderDetailParam : UserRequestBase
    {
        /// <summary>
        /// 订单明细单号(券三级ID)
        /// </summary>
        public string OrderItemId { get; set; }
    }
}
