using Newtonsoft.Json;
using RabbitMQ.Client;
using Raven.Message.RabbitMQ;
using Raven.Message.RabbitMQ.Abstract;
using Raven.Message.RabbitMQ.Configuration;
using Raven.Serializer;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Mc.ClientUser.MQ
{
    public class MQClient
    {

        #region Instance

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
                    Uri = System.Configuration.ConfigurationManager.AppSettings["RabbitMQ_Data"],
                    Name = "rabbit",
                    SerializerType = SerializerType.NewtonsoftJson
                };
                config.ExchangeConfigurations = new Dictionary<string, ExchangeConfiguration>();
                config.ExchangeConfigurations.Add("event_exchange", new ExchangeConfiguration("event_exchange"));
                _mqclient = ClientFactory.Create(config, new MyLog());
            }
        }

        #endregion
        private IRabbitClient _mqclient;
        public IRabbitClient mqclient
        {
            get
            {
                return _mqclient;
            }
        }

        /// <summary>
        /// 增加本地序列化兼容
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="queue"></param>
        /// <param name="exchange"></param>
        /// <param name="routeKey"></param>
        /// <param name="onRecived"></param>
        /// <returns></returns>
        public bool Subscribe<T>(string queue, string exchange, string routeKey, Func<T, bool> onRecived) where T : class, new()
        {
            return mqclient.Subscribe(queue, exchange, routeKey, (message) => OnSubscribe(message, onRecived));
        }

        private bool OnSubscribe<T>(string message, Func<T, bool> onRecived) where T : class, new()
        {
            try
            {
                var obj = JsonConvert.DeserializeObject<T>(message);
                return onRecived(obj);
            }
            catch (Exception ex)
            {
                // TODO: add NLog
                Thread.Sleep(200);
                return false;
            }
        }
    }

    public class MyLog : ILog
    {
        public void LogDebug(string info, object dataObj)
        {
            Util.Loger.GetInstance.LogDebug(info);
        }

        public void LogError(string errorMessage, Exception ex, object dataObj)
        {
            Util.Loger.GetInstance.LogError(ex, dataObj);
        }
    }
}
