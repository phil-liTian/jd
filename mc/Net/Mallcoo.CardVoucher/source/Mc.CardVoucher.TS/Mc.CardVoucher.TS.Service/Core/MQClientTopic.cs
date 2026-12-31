using RabbitMQ.Client;
using Raven.Message.RabbitMQ;
using Raven.Message.RabbitMQ.Abstract;
using Raven.Message.RabbitMQ.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TS.Service.Core
{
    /// <summary>
    /// topic exchange模式的mq客户端
    /// </summary>
    public class MQClientTopic
    {
        /// <summary>
        /// RabbitMQ默认的客户端名 - 默认模式
        /// </summary>
        public const string Name = "CouponTopic";

        private static string ConnectionString => System.Configuration.ConfigurationManager.AppSettings["RabbitMq_Connection_String"];

        /// <summary>
        /// 获取RabbitMQ客户端
        /// </summary>
        /// <param name="connectionString">连接地址</param>
        /// <param name="name">客户端名称</param>
        /// <returns></returns>
        public static IRabbitClient GetClient(string connectionString, string name)
        {
            if (string.IsNullOrEmpty(name)) { name = Name; }
            if (string.IsNullOrEmpty(connectionString)) { connectionString = ConnectionString; }

            var config = new Raven.Message.RabbitMQ.Configuration.ClientConfiguration()
            {
                Uri = connectionString,
                Name = name,
                SerializerType = Raven.Serializer.SerializerType.NewtonsoftJson,
            };
            config.AddExchangeConfiguration(new ExchangeConfiguration() { Name = name, Durable = true, ExchangeType = ExchangeType.Topic });

            return ClientFactory.Create(config, new Log());
        }

        /// <summary>
        /// 获取RabbitMQ客户端
        /// </summary>
        /// <param name="name">客户端名称</param>
        /// <returns></returns>
        public static IRabbitClient GetClient(string name)
        {
            return GetClient("", name);
        }

        /// <summary>
        /// 获取RabbitMQ客户端
        /// </summary>
        /// <returns></returns>
        public static IRabbitClient GetClient()
        {
            return GetClient(Name);
        }
    }
}
