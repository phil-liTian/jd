using Mc.PromotionService.EventDiscountMQ.Client;
using Mc.PromotionService.EventDiscountMQ.Model;
using Raven.Message.RabbitMQ.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PromotionService.EventDiscountMQ.MQ
{
    /// <summary>
    /// 优惠领取消息队列
    /// </summary>
    public class PromotionReceiveMQ
    {
        #region GetInstance

        private static Lazy<PromotionReceiveMQ> _instance = new Lazy<PromotionReceiveMQ>(() => new PromotionReceiveMQ());

        public static PromotionReceiveMQ GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion

        private static string ROUTE_KEY = "PromotionReceive.RoteKey";
        private static string EXCHANGE = "PromotionReceive.Notify";
        private static IRabbitClient _clinet = RabbitMQClient.GetClient;
        public bool Publish(PromotionReceiveMQModel sign)
        {
            return _clinet.Publish(sign, ROUTE_KEY, EXCHANGE);
        }

    }
}
