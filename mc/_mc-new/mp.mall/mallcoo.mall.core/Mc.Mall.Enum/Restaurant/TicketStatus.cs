using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace Mc.Mall.Enum
{
    /// <summary>
    /// 票据状态
    /// <remarks></remarks>
    /// </summary>
    public enum TicketStatus
    {
        /// <summary>
        /// 用户已取消|-1
        /// </summary>
        Canceled = -1,

        /// <summary>
        /// 过号未到达|0
        /// </summary>
        Passed = 0,

        /// <summary>
        /// 已领号|1
        /// </summary>
        Normal = 1,

        /// <summary>
        /// 用户已到达|2
        /// </summary>
        Arrived = 2,
        /// <summary>
        /// 处理中（适用于遥控餐厅等异步领号的设备）
        /// </summary>
        Processing = 3,

        /// <summary>
        /// 叫号
        /// </summary>
        Yelling = 4,

        /// <summary>
        /// 失败
        /// </summary>
        Error = 5
    }

    /// <summary>
    /// 
    /// </summary>
    public enum TicketOrderStatus
    {
        /// <summary>
        /// 订单关闭
        /// </summary>
        [Description("已关闭")]
        Closed = -2,

        /// <summary>
        /// 未知
        /// </summary>
        [Description("--")]
        UnKnow = 0,

        /// <summary>
        /// 已取消
        /// </summary>
        [Description("已取消")]
        Canceled = -1,

        /// <summary>
        /// 处理中
        /// </summary>
        [Description("处理中")]
        Dealing = 1,

        /// <summary>
        /// 订单完成
        /// </summary>
        [Description("已完成")]
        Finshed = 2,
    }
}
