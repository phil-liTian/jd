using RabbitMQ.Client;
using Raven.Message.RabbitMQ;
using Raven.Message.RabbitMQ.Abstract;
using Raven.Message.RabbitMQ.Configuration;
using Raven.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.Core
{
     public class MQTopicHelper
    {
        #region Instance

        private static Lazy<MQTopicHelper> _instance = new Lazy<MQTopicHelper>(() => new MQTopicHelper());
        public static MQTopicHelper Instance
        {
            get
            {
                return _instance.Value;
            }
        }
        private MQTopicHelper()
        {
            if (_mqClientTopic == null)
            {
                var config = new ClientConfiguration
                {
                    Uri = WebConfig.RabbitMq_Connection_String,
                    Name = "shoppingRabbitTopic",
                    SerializerType = SerializerType.NewtonsoftJson
                };
                config.ExchangeConfigurations = new Dictionary<string, ExchangeConfiguration>();
                config.ExchangeConfigurations.Add("usertopic", new ExchangeConfiguration("usertopic", exchangeType: ExchangeType.Topic));
                config.ExchangeConfigurations.Add(WebConfig.Coupon_Expire_Exchange, new ExchangeConfiguration(WebConfig.Coupon_Expire_Exchange, exchangeType: ExchangeType.Topic));
                _mqClientTopic = ClientFactory.Create(config);
            }
        }

        #endregion
        private IRabbitClient _mqClientTopic;
        public IRabbitClient mqClientTopic
        {
            get
            {
                return _mqClientTopic;
            }
        }
    }
}
