using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 开票订单状态
    /// </summary>
    public enum InvoiceOrderStatus
    { 
        /// <summary>
      /// 无意义数据 防止转换失败
      /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        /// 申请失败
        /// </summary>
        [Description("申请失败")]
        InvoiceApplyFail = 1,
        /// <summary>
        /// 开票中
        /// </summary>
        [Description("开票中")]
        Invoicing = 2,
        /// <summary>
        /// 开票成功
        /// </summary>
        [Description("开票成功")]
        InvoiceSuccess = 3,
        /// <summary>
        /// 开票失败
        /// </summary>
        [Description("开票失败")]
        InvoiceFail = 4,

    }
}
