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

namespace Mc.ClientUser.MQ
{
    public class MQClientTopic
    {

        #region Instance

        private static Lazy<MQClientTopic> _instance = new Lazy<MQClientTopic>(() => new MQClientTopic());
        public static MQClientTopic Instance
        {
            get
            {
                return _instance.Value;
            }
        }
        private MQClientTopic()
        {
            if (_mqClientTopic == null)
            {
                var config = new ClientConfiguration
                {
                    Uri = System.Configuration.ConfigurationManager.AppSettings["RabbitMQ_Data"],
                    Name = "userRabbitTopic",
                    SerializerType = SerializerType.NewtonsoftJson
                };
                config.ExchangeConfigurations = new Dictionary<string, ExchangeConfiguration>();
                config.ExchangeConfigurations.Add("usertopic", new ExchangeConfiguration("usertopic", exchangeType: ExchangeType.Topic));
                _mqClientTopic = ClientFactory.Create(config, new MyLog());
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
