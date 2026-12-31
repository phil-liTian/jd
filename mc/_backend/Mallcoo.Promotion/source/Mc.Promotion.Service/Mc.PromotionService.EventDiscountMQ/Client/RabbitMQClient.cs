using Raven.Message.RabbitMQ;
using Raven.Message.RabbitMQ.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PromotionService.EventDiscountMQ.Client
{
    /// <summary>
    /// RabbitMQClient
    /// </summary>
    public class RabbitMQClient
    {
        /// <summary>
        /// RabbitMQ默认的客户端名
        /// </summary>
        private const string Name = "Promotion";
        private static IRabbitClient _client;

        #region 获取实例
        /// <summary>
        /// 获取RabbitMQ客户端
        /// </summary>
        /// <returns></returns>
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
        #endregion

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="connectionString">消息队列连接字符串</param>
        /// <param name="clientName">客户端名（可选，默认Activity）</param>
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

        /// <summary>
        /// 获取RabbitMQ客户端
        /// </summary>
        /// <param name="connectionString">连接地址</param>
        /// <param name="name">客户端名称</param>
        /// <returns></returns>
        private static IRabbitClient CreateClient(string connectionString, string name)
        {
            if (string.IsNullOrEmpty(name)) { name = Name; }

            return ClientFactory.Create(new Raven.Message.RabbitMQ.Configuration.ClientConfiguration()
            {
                Uri = connectionString,
                Name = name,
                SerializerType = Raven.Serializer.SerializerType.NewtonsoftJson,
            }, new RabbitMQLog());
        }
    }

    /// <summary>
    /// RabbitMQLog
    /// </summary>
    internal class RabbitMQLog : Raven.Message.RabbitMQ.Abstract.ILog
    {
        void ILog.LogDebug(string info, object dataObj)
        {
            Console.WriteLine(info);
        }

        void ILog.LogError(string errorMessage, Exception ex, object dataObj)
        {
            Console.WriteLine(errorMessage);
            Console.WriteLine(ex);
        }
    }
}
