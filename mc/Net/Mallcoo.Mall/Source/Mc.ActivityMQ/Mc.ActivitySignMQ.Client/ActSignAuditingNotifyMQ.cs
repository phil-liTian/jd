using Raven.Message.RabbitMQ.Abstract;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.ActivitySignMQ.Client
{
    /// <summary>
    /// 活动报名审核通知
    /// </summary>
    public class ActSignAuditingNotifyMQ
    {
        private static Lazy<ActSignAuditingNotifyMQ> _instance = new Lazy<ActSignAuditingNotifyMQ>(() => new ActSignAuditingNotifyMQ());

        private static string QUNEUE_NAME = "Activity.ActSignAuditingNotify";

        private static string ROUTE_KEY = "ActSignAuditingNotify.RoteKey";

        private static string EXCHANGE = "ActSignAuditingNotify.Notify";

        private static IRabbitClient _clinet = RabbitActivityMQClient.GetClient;

        public static ActSignAuditingNotifyMQ GetInstance => _instance.Value;
        /// <summary>
        /// 发布订阅
        /// </summary>
        /// <param name="refundSign"></param>
        /// <returns></returns>
        public bool Publish(ActSignAuditingNotifyItem auditingSign)
        {
            return _clinet.Publish(auditingSign, ROUTE_KEY, EXCHANGE);
        }
    }
}
