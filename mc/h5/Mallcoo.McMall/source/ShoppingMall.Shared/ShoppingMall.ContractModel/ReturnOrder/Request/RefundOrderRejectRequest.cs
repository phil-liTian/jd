using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.ReturnOrder
{
    /// <summary>
    /// 退款审核驳回接口入参
    /// </summary>
    public class RefundOrderRejectRequest : SignBaseRequest
    {
        /// <summary>
        /// 退单ID
        /// </summary>
        public long ReturnOrderID { get; set; }

        /// <summary>
        /// 驳回原因
        /// </summary>
        public string Reason { get; set; }

        /// <summary>
        /// 操作人ID
        /// </summary>
        public long UpdateID { get; set; }

        /// <summary>
        /// 操作人名称
        /// </summary>
        public string UpdateName { get; set; }
    }
}
