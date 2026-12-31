using Raven.Message.RabbitMQ.Abstract;
using Raven.Message.RabbitMQ.Configuration;
using Raven.Message.RabbitMQ;
using Raven.Serializer;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Mallcoo.ActivitySigMq
{
    /// <summary>
    /// 
    /// </summary>
    public class RabbitActivityMQClient
    {
        private const string Name = "Activity";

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
                _client = CreateClient(connectionString, clientName ?? "Activity");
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
                name = "Activity";
            }

            return ClientFactory.Create(new ClientConfiguration
            {
                Uri = connectionString,
                Name = name,
                SerializerType = SerializerType.NewtonsoftJson
            }, new RabbitActivityMQLog());
        }
    }
}
