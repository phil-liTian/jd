using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.ReturnOrder.Request
{
    /// <summary>
    /// 自动审核自动确认退款
    /// </summary>
    public class AutoApproveAndDeliveredRequest
    {
        /// <summary>
        /// 退款单ID
        /// </summary>
        public long OrderReturnID { get; set; }
    }
}
