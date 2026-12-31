using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 拼团订单状态
    /// </summary>
    public enum GroupOrderStatus
    {
        /// <summary>
        /// 不存在 |0
        /// </summary>
        [Description("不存在")]
        None = 0,

        /// <summary>
        /// 未开团 |1
        /// </summary>
        [Description("未开团")]
        Request = 1,
       
        /// <summary>
        /// 拼团中|2
        /// </summary>
        [Description("拼团中")]
        OnGrouping = 2,

        /// <summary>
        /// Success | 3
        /// </summary>
        [Description("拼团成功")]
        Success = 3,

        /// <summary>
        /// Failed|4
        /// </summary>
        [Description("拼团失败")]
        Failed = 4,

        /// <summary>
        /// 系统关闭|5
        /// 用于未支付超时后状态处理
        /// </summary>
        [Description("系统关闭")]
        SystemClose = 5,
    }
}
