using RabbitMQ.Client;
using Raven.Message.RabbitMQ;
using Raven.Message.RabbitMQ.Abstract;
using Raven.Message.RabbitMQ.Configuration;
using Raven.Serializer;


namespace Mallcoo.Park.ParkingSevice.Util
{
    /// <summary>
    /// 消息队列Client
    /// </summary>
    public class MQClient
    {
        private static Lazy<MQClient> _instance = new Lazy<MQClient>(() => new MQClient());

        public static MQClient Instance
        {
            get
            {
                return _instance.Value;
            }
        }

        private MQClient()
        {
            if (_mqclient == null)
            {
                var config = new ClientConfiguration
                {
                    Uri = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["RabbitMQ:Connection"],
                    Name = "uuidRabbit",
                    SerializerType = SerializerType.NewtonsoftJson
                };
                config.ExchangeConfigurations = new Dictionary<string, ExchangeConfiguration>();
                config.ExchangeConfigurations.Add("usertopic", new ExchangeConfiguration("usertopic", exchangeType:  ExchangeType.Topic));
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
