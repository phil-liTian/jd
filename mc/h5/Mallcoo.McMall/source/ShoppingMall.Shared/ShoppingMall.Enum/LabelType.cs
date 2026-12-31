using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 标签类型
    /// </summary>
    public enum LabelType
    {
        /// <summary>
        /// 商品标签
        /// </summary>
        [Description("商品标签")]
        Product=1,

        /// <summary>
        /// 商品服务标签
        /// </summary>
        [Description("商品服务标签")]
        Service_Product =2,
    }
}
