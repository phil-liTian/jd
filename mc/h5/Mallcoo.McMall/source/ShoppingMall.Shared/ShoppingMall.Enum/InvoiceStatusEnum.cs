using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 开票状态
    /// </summary>
    public enum InvoiceStatusEnum
    {

        /// <summary>
        /// 无需开票
        /// </summary>
        None=0,

        /// <summary>
        /// 申请中
        /// </summary>
        Apply=1,

        /// <summary>
        /// 开票成功
        /// </summary>
        Success =10,

        /// <summary>
        /// 开票失败(无可开票商品)
        /// </summary>
        Fail = 20,
    }
}
