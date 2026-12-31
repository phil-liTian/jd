using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 满减 优惠类别
    /// </summary>
    [Description("优惠类别")]
    public enum DiscountType : int
    {
        /// <summary>
        /// 无意义 | 0
        /// </summary>
        [Description("")]
        None = 0,

        /// <summary>
        /// 优惠金额 | 1
        /// </summary>
        [Description("优惠")]
        DiscountAmount = 1,

        /// <summary>
        /// 打折（折扣率） | 2
        /// </summary>
        [Description("打折")]
        DiscountRate = 2
    }
}
