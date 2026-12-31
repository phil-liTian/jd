using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.Order
{
    /// <summary>
    /// 查询订单信息
    /// </summary>
    public class QueryOrderParam : UserRequestBase
    {
        /// <summary>
        /// 团购订单号
        /// </summary>
        public string OrderId { get; set; }
    }
}
