using Raven.Message.RabbitMQ;
using Raven.Message.RabbitMQ.Abstract;
using Raven.Message.RabbitMQ.Configuration;
using Raven.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.API.Business
{
    /// <summary>
    /// 猫管家消息队列客户端
    /// </summary>
    public class CatCouponMQClient
    {
        private static Lazy<CatCouponMQClient> _instance = new Lazy<CatCouponMQClient>(() => new CatCouponMQClient());

        public static CatCouponMQClient Instance
        {
            get
            {
                return _instance.Value;
            }
        }

        private CatCouponMQClient()
        {
            if (_mqclient == null)
            {
                var config = new ClientConfiguration
                {
                    Uri = System.Configuration.ConfigurationManager.AppSettings["RabbitMQ_CatCoupon"],
                    Name = "catcouponRabbit",
                    SerializerType = SerializerType.NewtonsoftJson
                };
                config.ExchangeConfigurations = new Dictionary<string, ExchangeConfiguration>();
                config.ExchangeConfigurations.Add("catcoupon_exchange", new ExchangeConfiguration("catcoupon_exchange"));
                _mqclient = ClientFactory.Create(config);
            }
        }

        private IRabbitClient _mqclient;
        public IRabbitClient MqClient
        {
            get
            {
                return _mqclient;
            }
        }
    }
}
