using System;

namespace Mc.PayCenter.Protocol.Responses
{
    /// <summary>
    /// 订单日志内容响应
    /// </summary>
    public class OrderLogResponse
    {
        /// <summary>
        /// 事件产生的原因
        /// </summary>
        public string Remark { get; set; }
        /// <summary>
        /// 事件产生的时间
        /// </summary>
        public DateTime EventTime { get; set; }
    }
}
