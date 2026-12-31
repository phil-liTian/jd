using Mc.MemberPro.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ContractModel.Service.V1.Order
{
    /// <summary>
    /// 批量删除待支付订单请求
    /// </summary>
    public class BCExpiredOrdersRequest : BaseRequest
    {
        /// <summary>
        /// 订单IDs
        /// </summary>
        public List<long> OrderIDs { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Comment { get; set; }
    }
}
