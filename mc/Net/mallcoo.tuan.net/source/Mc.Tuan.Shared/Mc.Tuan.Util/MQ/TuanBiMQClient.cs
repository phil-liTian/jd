using Raven.Message.RabbitMQ;
using Raven.Message.RabbitMQ.Abstract;
using Raven.Message.RabbitMQ.Configuration;
using Raven.Serializer;

namespace Mc.Tuan.Util
{
    /// <summary>
    /// Bi消息队列客户端
    /// </summary>
    public class TuanBiMQClient
    {
        private static Lazy<TuanBiMQClient> _instance = new Lazy<TuanBiMQClient>(() => new TuanBiMQClient());

        public static TuanBiMQClient Instance
        {
            get
            {
                return _instance.Value;
            }
        }

        private TuanBiMQClient()
        {
            if (_mqclient == null)
            {
                var config = new ClientConfiguration
                {
                    Uri = GlobalConfigContainerUtil.Instance().TuanBi_RabbitMQ,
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
