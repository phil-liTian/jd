using Raven.Message.RabbitMQ;
using Raven.Message.RabbitMQ.Abstract;
using Raven.Message.RabbitMQ.Configuration;
using Raven.Serializer;

namespace Mc.PayCenter.Util.MQ
{
    /// <summary>
    /// 支付中心消息队列客户端
    /// </summary>
    public class PayShareMQClient
    {
        private static Lazy<PayShareMQClient> _instance = new Lazy<PayShareMQClient>(() => new PayShareMQClient());

        public static PayShareMQClient Instance
        {
            get
            {
                return _instance.Value;
            }
        }

        private PayShareMQClient()
        {
            if (_mqclient == null)
            {
                var config = new ClientConfiguration
                {
                    Uri = GlobalConfigContainerUtil.Instance().RabbitMQ_PayCenter,
                    Name = "paycenterShareRabbit",
                    SerializerType = SerializerType.NewtonsoftJson
                };
                config.ExchangeConfigurations = new Dictionary<string, ExchangeConfiguration>();
                config.ExchangeConfigurations.Add("paycenter_share_exchange", new ExchangeConfiguration("paycenter_share_exchange"));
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
