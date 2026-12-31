using Raven.Message.RabbitMQ;
using Raven.Message.RabbitMQ.Abstract;
using Raven.Message.RabbitMQ.Configuration;
using Raven.Serializer;

namespace Mc.Tuan.Util.MQ
{
    public class CouponMQClient
    {
        private static Lazy<CouponMQClient> _instance = new Lazy<CouponMQClient>(() => new CouponMQClient());



        public static CouponMQClient Instance
        {
            get
            {
                return _instance.Value;
            }
        }



        private CouponMQClient()
        {
            if (_mqclient == null)
            {
                var config = new ClientConfiguration
                {
                    Uri = GlobalConfigContainerUtil.Instance().Coupon_RabbitMQUrl,
                    Name = "tuanCouponRabbit",
                    SerializerType = SerializerType.NewtonsoftJson
                };
                config.ExchangeConfigurations = new Dictionary<string, ExchangeConfiguration>();
                config.ExchangeConfigurations.Add("tuan_coupon_exchange", new ExchangeConfiguration("tuan_coupon_exchange"));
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
