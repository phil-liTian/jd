using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.ActivitySignMQ.Client
{
    /// <summary>
    /// 回退返回参数
    /// </summary>
    public class ActivitySignRefundMQItem
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 活动ID
        /// </summary>
        public long ActID { get; set; }
        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }
        /// <summary>
        /// 场次ID
        /// </summary>
        public long SessionID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 报名时间
        /// </summary>
        public string SignTime { get; set; }
        /// <summary>
        /// 回退时间
        /// </summary>
        public string RefundTime { get; set; }
        /// <summary>
        /// 数量
        /// </summary>
        public int RefundCount { get; set; }
    }
}
