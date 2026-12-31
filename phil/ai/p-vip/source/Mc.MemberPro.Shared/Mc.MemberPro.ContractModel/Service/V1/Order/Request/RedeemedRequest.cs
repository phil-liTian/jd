using Mc.MemberPro.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ContractModel.Service.V1.Order
{
    /// <summary>
    /// 兑换码兑换完成请求
    /// </summary>
    public class ReleasedRequest : BaseRequest
    {
        /// <summary>
        /// 兑换码明细ID
        /// </summary>
        public long RedeemCodeDetailID { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }
    }
}
