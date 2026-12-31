using Raven.Message.RabbitMQ.Abstract;
using Raven.Message.RabbitMQ;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Tuan.Util;

namespace Mc.Tuan.AllClientService
{
    public class RabbitMQClient
    {
        /// <summary>
        /// RabbitMQ默认的客户端名
        /// </summary>
        private const string Name = "Coupon";

        //
        private static RabbitMQClient _instance = null;
        private static IRabbitClient _client;

        #region 获取实例
        /// <summary>
        /// 获取实例
        /// </summary>
        public static RabbitMQClient GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行RabbitMQClient.Init初始化方法");
                }
                return _instance;
            }
        }
        #endregion

        /// <summary>
        /// Init
        /// </summary>
        /// <param name="connectionName"></param>
        public static void Init(string connectionStr)
        {
            try
            {
                if(string.IsNullOrEmpty(connectionStr))
                {
                    connectionStr = GlobalConfigContainerUtil.Instance().RabbitMq_Connection_String;
                }
                _client = GetClient(connectionStr, Name);
                _instance = new RabbitMQClient();

            }
            catch (Exception ex)
            {
                throw new Exception("RabbitMQClinet初始化异常，检查是否正确配置连接字符串");

            }

        }

        /// <summary>
        /// 获取RabbitMQ客户端
        /// </summary>
        /// <param name="connectionString">连接地址</param>
        /// <param name="name">客户端名称</param>
        /// <returns></returns>
        private static IRabbitClient GetClient(string connectionString, string name)
        {
            if (string.IsNullOrEmpty(name)) { name = Name; }

            var config = new Raven.Message.RabbitMQ.Configuration.ClientConfiguration()
            {
                Uri = connectionString,
                Name = name,
                SerializerType = Raven.Serializer.SerializerType.NewtonsoftJson,
            }
            //.AddExchangeConfiguration(ExchangeConfiguration.Default("enterprisewx.service.topic.exchange", ExchangeType.Topic));
            ;
            return ClientFactory.Create(config);//, new RabbitMQLog()
        }

        /// <summary>
        /// 订阅消息
        /// </summary>
        /// <param name="bzLog"></param>
        /// <returns></returns>
        public bool Subscribe(string queue, string exchange, string routeKey, Func<string, bool> onRecived)
        {
            return _client.Subscribe(queue, exchange, routeKey, onRecived);
        }
    }
}
