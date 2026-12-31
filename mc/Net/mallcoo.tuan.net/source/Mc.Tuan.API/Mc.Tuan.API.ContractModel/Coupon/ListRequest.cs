using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.Coupon
{
    /// <summary>
    /// 券列表查询
    /// </summary>
    public class ListRequest : UserRequestBase
    {
        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderId { get; set; }
    }
}
