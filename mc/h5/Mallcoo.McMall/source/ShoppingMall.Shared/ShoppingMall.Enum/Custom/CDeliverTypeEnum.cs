using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Custom
{
    /// <summary>
    /// 定制订单 配送方式
    /// </summary>
    public enum CDeliverTypeEnum
    {
        /// <summary>
        /// 邮寄单|1
        /// </summary>
        [Description("邮寄单")]
        Logistics = 1,

        /// <summary>
        /// 储存单|2
        /// </summary>
        [Description("储存单")]
        Deposit = 2,
    }
}
