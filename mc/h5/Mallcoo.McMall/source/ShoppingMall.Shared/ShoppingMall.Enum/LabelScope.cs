using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 商品服务标签适用范围
    /// </summary>
    public enum LabelScope
    {
        /// <summary>
        /// 无意义 | 0
        /// </summary>
        [Description("")]
        None = 0,

        /// <summary>
        /// 全场通用 | 1
        /// </summary>
        [Description("全场通用")]
        Universal = 1,

        /// <summary>
        /// 商场自营商户通用 | 2
        /// </summary>
        [Description("商场自营商户通用")]
        MallSelfShopGeneral = 2,

        /// <summary>
        /// 不通用 | 3
        /// </summary>
        [Description("不通用")]
        NoGeneral = 3,
    }
}
