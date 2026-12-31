using RabbitMQ.Client;
using Raven.Message.RabbitMQ;
using Raven.Message.RabbitMQ.Abstract;
using Raven.Message.RabbitMQ.Configuration;
using Raven.Serializer;
using System;
using System.Collections.Generic;

namespace Mc.ClientUser.MQ
{
    public class MQClientRiskCenter
    {
        #region Instance

        private static Lazy<MQClientRiskCenter> _instance = new Lazy<MQClientRiskCenter>(() => new MQClientRiskCenter());
        public static MQClientRiskCenter Instance
        {
            get
            {
                return _instance.Value;
            }
        }

        private MQClientRiskCenter()
        {
            if (_mqClient == null)
            {
                var config = new ClientConfiguration
                {
                    Uri = System.Configuration.ConfigurationManager.AppSettings["RabbitMQ_Data"],
                    Name = "riskCenterRabbitTopic",
                    SerializerType = SerializerType.NewtonsoftJson
                };
                config.ExchangeConfigurations = new Dictionary<string, ExchangeConfiguration>();
                config.ExchangeConfigurations.Add("mbp.riskcenter.topic", new ExchangeConfiguration("mbp.riskcenter.topic", exchangeType: ExchangeType.Topic));
                _mqClient = ClientFactory.Create(config, new MyLog());
            }
        }

        #endregion

        private IRabbitClient _mqClient;
        public IRabbitClient mqClient
        {
            get
            {
                return _mqClient;
            }
        }
    }
}
