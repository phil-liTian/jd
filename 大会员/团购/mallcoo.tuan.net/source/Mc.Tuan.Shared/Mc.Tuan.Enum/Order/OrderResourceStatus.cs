using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Enum
{
    /// <summary>
    /// 订单资源状态
    /// </summary>
    public enum OrderResourceStatus
    {
        /// <summary>
        /// 空
        /// </summary>
        None = 0,
        /// <summary>
        /// 等待预约
        /// </summary>
        WaitBook = 10,
        /// <summary>
        /// 已经预约
        /// </summary>
        Booked = 20,
        /// <summary>
        /// 预约失败
        /// </summary>
        BookFailed = 30,

        /// <summary>
        /// 等待取消预约
        /// </summary>
        WaitReturnBook = 40,
        /// <summary>
        /// 预约已取消
        /// </summary>
        BookReturned = 50,
        /// <summary>
        /// 预约取消失败
        /// </summary>
        BookReturnFailed = 60,

        /// <summary>
        /// 等待消费
        /// </summary>
        WaitConsume = 70,
        /// <summary>
        /// 已消费
        /// </summary>
        Consumed = 80,
        /// <summary>
        /// 消费失败
        /// </summary>
        ConsumeFailed = 90,

        /// <summary>
        /// 等待退回
        /// </summary>
        WaitReturn = 100,
        /// <summary>
        /// 已退回
        /// </summary>
        Returned = 110,
        /// <summary>
        /// 退回失败
        /// </summary>
        ReturnFailed = 120,
        /// <summary>
        /// 退还中
        /// </summary>
        Returning = 130
    }
}
