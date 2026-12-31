using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    ///  搜索结果类型
    /// </summary>
    public enum SearchResultType
    {
        /// <summary>
        /// 商品|1
        /// </summary>
        [Description("商品")]
        Product = 1,

        /// <summary>
        /// 商户|2
        /// </summary>
        [Description("商户")]
        Shop = 2,
    }
}
