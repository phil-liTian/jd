using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 发票内容 类型
    /// </summary>
    public enum InvoiceContentType
    {
        /// <summary>
        /// 商品明细
        /// </summary>
        [Description("商品明细")]
        ProductDetail=1,
    }
}
