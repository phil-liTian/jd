using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 物流状态
    /// </summary>
    public enum LogisticsStatus
    {
        /// <summary>
        /// 未发货|1
        /// </summary>
        [Description("未发货")]
        UnSend = 1,
        /// <summary>
        /// 已发货|2
        /// </summary>
        [Description("已发货")]
        Sent = 2,
        /// <summary>
        /// 已收货|3
        /// </summary>
        [Description("已收货")]
        Received = 3,
        /// <summary>
        /// 退货中|4
        /// </summary>
        [Description("退货中")]
        Returning = 4,
        /// <summary>
        /// 已退货|5
        /// </summary>
        [Description("已退货")]
        Returned = 5,

        /// <summary>
        /// 已拒收|6
        /// </summary>
        [Description("已拒收")]
        Refused = 6,
    }
}
