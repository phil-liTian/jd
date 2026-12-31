using Mc.Settlement.Utils;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Raven.Message.RabbitMQ;
using Raven.Message.RabbitMQ.Abstract;
using Raven.Message.RabbitMQ.Configuration;
using Raven.Serializer;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Settlement.MQ
{

    public class MQClient
    {
        public MQClient(IOptions<RabbitMqSetting> setting)
        {
            if (_mqclient == null)
            {
                var config = new ClientConfiguration
                {
                    Uri = setting.Value.RabbitMQ_Data,
                    Name = "rabbit",
                    SerializerType = SerializerType.NewtonsoftJson
                };
                config.ExchangeConfigurations = new Dictionary<string, ExchangeConfiguration>();
                config.ExchangeConfigurations.Add("event_exchange", new ExchangeConfiguration("event_exchange"));
                _mqclient = ClientFactory.Create(config, new MyLog());
            }
        }
        private IRabbitClient _mqclient;
        public IRabbitClient mqclient
        {
            get
            {
                return _mqclient;
            }
        }
    }

    public class MyLog : ILog
    {
        public void LogDebug(string info, object dataObj)
        {

        }

        public void LogError(string errorMessage, Exception ex, object dataObj)
        {
            Console.WriteLine(ex.Message);
            //Util.Loger.GetInstance.LogError(ex, dataObj);
        }
    }
}
