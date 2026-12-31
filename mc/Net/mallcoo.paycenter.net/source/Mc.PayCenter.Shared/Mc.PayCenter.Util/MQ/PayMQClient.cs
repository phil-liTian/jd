using Raven.Message.RabbitMQ;
using Raven.Message.RabbitMQ.Abstract;
using Raven.Message.RabbitMQ.Configuration;
using Raven.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Util.MQ
{
    /// <summary>
    /// 支付中心消息队列客户端
    /// </summary>
    public class PayMQClient
    {
        private static Lazy<PayMQClient> _instance = new Lazy<PayMQClient>(() => new PayMQClient());

        public static PayMQClient Instance
        {
            get
            {
                return _instance.Value;
            }
        }

        private PayMQClient()
        {
            if (_mqclient == null)
            {
                var config = new ClientConfiguration
                {
                    Uri = GlobalConfigContainerUtil.Instance().RabbitMQ_PayCenter,
                    Name = "paycenterRabbit",
                    SerializerType = SerializerType.NewtonsoftJson
                };
                config.ExchangeConfigurations = new Dictionary<string, ExchangeConfiguration>();
                config.ExchangeConfigurations.Add("paycenter_exchange", new ExchangeConfiguration("paycenter_exchange"));
                config.ExchangeConfigurations.Add("pay.payExpireOrder", new ExchangeConfiguration("pay.payExpireOrder",exchangeType:"topic"));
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
