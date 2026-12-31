using Mc.Incentive.Task.Service.Config;
using RabbitMQ.Client;
using Raven.Message.RabbitMQ;
using Raven.Message.RabbitMQ.Abstract;
using Raven.Message.RabbitMQ.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Task.Service.mq
{
    /// <summary>
    /// rabbitmq客户端
    /// </summary>
    public class RabbitMqClient
    {
        private const string NAME = "default";


        private static ClientConfiguration _defaultConfig;

        /// <summary>
        /// 初始化
        /// </summary>
        public static void Init()
        {
            _defaultConfig = ClientConfiguration.Create(ServiceConfig.RabbitMq_Uri, NAME) // ClientConfiguration实例化的快捷写法
                       .AddExchangeConfiguration(ExchangeConfiguration.Default(ServiceConfig.RabbitMq_OrderPush_Exchange, ExchangeType.Topic)); // 添加Exchange申明,该方法可多次调用,添加多个不同的Exchange申明
        }

        public static IRabbitClient GetDefaultClient()
        {
            return ClientFactory.Create(_defaultConfig);
        }
    }
}
