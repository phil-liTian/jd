using Raven.Message.RabbitMQ;
using Raven.Message.RabbitMQ.Abstract;
using Raven.Message.RabbitMQ.Configuration;
using Raven.Serializer;

namespace Mc.Tuan.Util.MQ
{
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
                    Uri = GlobalConfigContainerUtil.Instance().PayCenter_RabbitMQUrl,
                    Name = "tuanPaycenterRabbit",
                    SerializerType = SerializerType.NewtonsoftJson
                };
                config.ExchangeConfigurations = new Dictionary<string, ExchangeConfiguration>();
                config.ExchangeConfigurations.Add("tuan_paycenter_exchange", new ExchangeConfiguration("tuan_paycenter_exchange"));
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
