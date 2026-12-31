using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 待办事项
    /// </summary>
    public  class TodoItemsModel
    {
        /// <summary>
        /// 需要处理的退单数量
        /// </summary>
        public long AuditingRefundOrderCount { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string RefundOrderListUrl { get; set; }
    }
}
