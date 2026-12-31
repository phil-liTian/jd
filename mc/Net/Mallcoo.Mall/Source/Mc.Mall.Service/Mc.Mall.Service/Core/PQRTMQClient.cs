using Raven.Message.RabbitMQ;
using Raven.Message.RabbitMQ.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.Core
{
    /// <summary>
    /// 小票二维码消息订阅 客户端
    /// </summary>
    public class PQRTMQClient
    {
        /// <summary>
        /// RabbitMQ默认的客户端名
        /// </summary>
        public const string Name = "PQRT";

        private const string QUNEUE_NAME = "PQRT.Scan.Record";
        private const string RouteKey = "PQRT.Scan.RouteKey";
        private const string Exchange = "PQRT.Scan.Notify";

        /// <summary>
        /// 获取RabbitMQ客户端
        /// </summary>
        /// <param name="connectionString">连接地址</param>
        /// <param name="name">客户端名称</param>
        /// <returns></returns>
        public static IRabbitClient GetClient(string connectionString, string name)
        {
            if (string.IsNullOrEmpty(name)) { name = Name; }

            return ClientFactory.Create(new Raven.Message.RabbitMQ.Configuration.ClientConfiguration()
            {
                Uri = connectionString,
                Name = name,
                SerializerType = Raven.Serializer.SerializerType.NewtonsoftJson,
            });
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

        /// <summary>
        /// 发布带参二维码事件
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="t"></param>
        /// <returns></returns>
        public static bool Publish<T>(T t)
        {
            return GetClient().Publish(t, RouteKey, Exchange);
        }

    }
}
