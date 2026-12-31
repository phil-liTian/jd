using Raven.Message.RabbitMQ;
using Raven.Message.RabbitMQ.Abstract;
using Raven.Message.RabbitMQ.Configuration;
using Raven.Serializer;
using System;
using System.Collections.Generic;

namespace Mc.PayCenter.Util
{
    /// <summary>
    /// 车场消息队列客户端
    /// </summary>
    public class ParkMQClient
    {
        private static Lazy<ParkMQClient> _instance = new Lazy<ParkMQClient>(() => new ParkMQClient());

        public static ParkMQClient Instance
        {
            get
            {
                return _instance.Value;
            }
        }


        private ParkMQClient()
        {
            if (_mqclient == null)
            {
                var config = new ClientConfiguration
                {
                    Uri = GlobalConfigContainerUtil.Instance().Park_RabbitMQ,
                    Name = "paycenterParkRabbit",
                    SerializerType = SerializerType.NewtonsoftJson
                };
                config.ExchangeConfigurations = new Dictionary<string, ExchangeConfiguration>();
                config.ExchangeConfigurations.Add("paycenter_park_exchange", new ExchangeConfiguration("paycenter_park_exchange"));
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
