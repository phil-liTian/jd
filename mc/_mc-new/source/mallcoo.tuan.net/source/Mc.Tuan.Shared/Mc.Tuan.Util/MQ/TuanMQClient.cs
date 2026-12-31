using Raven.Message.RabbitMQ;
using Raven.Message.RabbitMQ.Abstract;
using Raven.Message.RabbitMQ.Configuration;
using Raven.Serializer;

namespace Mc.Tuan.Util
{
    /// <summary>
    /// Bi消息队列客户端
    /// </summary>
    public class TuanMQClient
    {
        private static Lazy<TuanMQClient> _instance = new Lazy<TuanMQClient>(() => new TuanMQClient());

        public static TuanMQClient Instance
        {
            get
            {
                return _instance.Value;
            }
        }

        private TuanMQClient()
        {
            if (_mqclient == null)
            {
                var config = new ClientConfiguration
                {
                    Uri = GlobalConfigContainerUtil.Instance().Tuan_RabbitMQ,
                    Name = "tuanBiRabbit",
                    SerializerType = SerializerType.NewtonsoftJson
                };
                config.ExchangeConfigurations = new Dictionary<string, ExchangeConfiguration>();
                config.ExchangeConfigurations.Add("tuanBi_exchange", new ExchangeConfiguration("tuanBi_exchange"));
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
