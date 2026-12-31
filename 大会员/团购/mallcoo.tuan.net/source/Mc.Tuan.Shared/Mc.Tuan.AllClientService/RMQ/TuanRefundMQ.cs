using Raven.Message.RabbitMQ.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.AllClientService.RMQ
{
    /// <summary>
    /// 团购退款
    /// </summary>
     
    public class TuanRefundMQ
    {
        private static Lazy<TuanRefundMQ> _instance = new Lazy<TuanRefundMQ>(() => new TuanRefundMQ());

        private static string ROUTE_KEY = "TuanRefund.RoteKey";
        private static string EXCHANGE = "TuanRefund.Notify";
        private static IRabbitClient _clinet = TuanRabbitMQClient.GetClient;
        public static TuanRefundMQ GetInstance => _instance.Value;
        /// <summary>
        /// 发布
        /// </summary>
        /// <param name="refundSign"></param>
        /// <returns></returns>
        public bool Publish(TuanRefundInfoItem refundSign)
        {
            return _clinet.Publish(refundSign, ROUTE_KEY, EXCHANGE);
        }

    }
}
