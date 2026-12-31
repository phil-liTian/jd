using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 发票开具方式
    /// </summary>
    public enum InvoiceIssuedType
    {
        /// <summary>
        /// 无发票
        /// </summary>
        [Description("无")]
        None=0,

        /// <summary>
        /// 普通发票（纸质）
        /// </summary>
        [Description("普通发票")]
        Ordinary = 1,
        /// <summary>
        /// 增值税发票（纸质）
        /// </summary>
        [Description("增值税发票")]
        VATInvoice = 2
    }
}
