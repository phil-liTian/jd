using Raven.Message.RabbitMQ.Abstract;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Mallcoo.ActivitySigMq
{
    /// <summary>
    /// 活动报名取消
    /// </summary>
    public class ActivitySignRefundMQ
    {
        private static Lazy<ActivitySignRefundMQ> _instance = new Lazy<ActivitySignRefundMQ>(() => new ActivitySignRefundMQ());

        private static string QUNEUE_NAME = "Activity.ActivitySignRefund";

        private static string ROUTE_KEY = "ActivitySignRefund.RoteKey";

        private static string EXCHANGE = "ActivitySignRefund.Notify";

        private static IRabbitClient _clinet = RabbitActivityMQClient.GetClient;

        public static ActivitySignRefundMQ GetInstance => _instance.Value;
        /// <summary>
        /// 发布订阅
        /// </summary>
        /// <param name="refundSign"></param>
        /// <returns></returns>
        public bool Publish(ActivitySignRefundMQItem refundSign)
        {
            return _clinet.Publish(refundSign, ROUTE_KEY, EXCHANGE);
        }
    }
}
