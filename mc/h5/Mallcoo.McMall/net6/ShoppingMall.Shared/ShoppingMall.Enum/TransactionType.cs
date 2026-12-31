using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    public enum TransactionType : int
    {
        /// <summary>
        /// 订单提交（RID关联OrderTrade表的ID）|1
        /// </summary>
        OrderConfirm = 1,

        /// <summary>
        /// 提交退单申请（RID关联OrderID）|2
        /// </summary>
        ReturnOrder = 2
    }
}
