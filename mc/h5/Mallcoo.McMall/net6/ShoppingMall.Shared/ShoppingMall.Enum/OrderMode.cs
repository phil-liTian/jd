using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    public enum OrderMode : int
    {
        /// <summary>
        /// 下单 | 1
        /// </summary>
        [Description("下单")]
        Order = 1,
        /// <summary>
        /// 退单 | 2
        /// </summary>
        [Description("退单")]
        ReplenishOrder = 2,
    }
}
