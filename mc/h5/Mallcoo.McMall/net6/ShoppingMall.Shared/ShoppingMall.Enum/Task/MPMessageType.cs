using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// Mp消息推送类型
    /// </summary>
    public enum MPMessageType
    {
        /// <summary>
        /// 下单
        /// </summary>
        Order=1,
        /// <summary>
        /// 退单
        /// </summary>
        Return=2,
        /// <summary>
        /// 售后
        /// </summary>
        AfterSale=3
    }

}
