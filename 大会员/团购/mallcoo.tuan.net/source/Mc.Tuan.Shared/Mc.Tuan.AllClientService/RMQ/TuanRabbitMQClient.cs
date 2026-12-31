using Raven.Message.RabbitMQ;
using Raven.Message.RabbitMQ.Abstract;
using Raven.Message.RabbitMQ.Configuration;
using Raven.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.AllClientService.RMQ
{
    /// <summary>
    /// 团购发布订阅
    /// </summary>
    public class TuanRabbitMQClient
    {
        /// <summary>
        /// RabbitMQ默认的客户端名
        /// </summary>
        private const string Name = "Tuan";

        private static IRabbitClient _client;

        internal static IRabbitClient GetClient
        {
            get
            {
                if (_client == null)
                {
                    throw new Exception("请先执行RabbitMQClient.Init初始化方法");
                }

                return _client;
            }
        }
        public static void Init(string connectionString, string clientName = null)
        {
            try
            {
                _client = CreateClient(connectionString, clientName ?? Name);
            }
            catch (Exception)
            {
                throw new Exception("消息队列队列客户端初始化异常，检查是否正确配置连接字符串");
            }
        }

        private static IRabbitClient CreateClient(string connectionString, string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                name = Name;
            }

            return ClientFactory.Create(new ClientConfiguration
            {
                Uri = connectionString,
                Name = name,
                SerializerType = SerializerType.NewtonsoftJson
            }, new TuanRabbitMQLog());
        }

    }
}
