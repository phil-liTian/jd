using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 发货状态
    /// </summary>
    public enum DeliveryStatus
    {
        /// <summary>
        /// 发货中
        /// </summary>
        [Description("发货中")]
        InProgress=1,
        /// <summary>
        /// 发货成功
        /// </summary>
        [Description("发货成功")]
        Success = 2,
        /// <summary>
        /// 发货失败
        /// </summary>
        [Description("发货失败")]
        Fail = 3,

    }
}
