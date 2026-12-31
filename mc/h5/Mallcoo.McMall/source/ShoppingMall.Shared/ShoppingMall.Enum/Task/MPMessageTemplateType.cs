using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 商户消息模板类型
    /// </summary>
    public enum MPMessageTemplateType
    {
        /// <summary>
        /// 下单
        /// </summary>
        NewOrderNotify = 1,
        /// <summary>
        /// 售后
        /// </summary>
        AftersaleHandle = 2
    }
}
