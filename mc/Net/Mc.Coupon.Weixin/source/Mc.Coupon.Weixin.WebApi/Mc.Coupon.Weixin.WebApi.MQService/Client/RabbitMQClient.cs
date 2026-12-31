using RabbitMQ.Client;
using Raven.Message.RabbitMQ;
using Raven.Message.RabbitMQ.Abstract;
using Raven.Message.RabbitMQ.Configuration;
using System;
using System.Collections.Generic;

namespace Mc.Coupon.Weixin.WebApi.MQService.Client
{
    /// <summary>
    /// RabbitMQClient
    /// </summary>
    public class RabbitMQClient
    {
        /// <summary>
        /// RabbitMQ默认的客户端名
        /// </summary>
        private const string Name = "CouponWeixin";
        private static string EXCHANGE = "CouponCenter.Notify.UseStatus";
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
            var exchangeConfig = new Dictionary<string, ExchangeConfiguration>();
            exchangeConfig.Add(EXCHANGE, ExchangeConfiguration.Default(EXCHANGE));
            return ClientFactory.Create(new ClientConfiguration
            {
                Uri = connectionString,
                Name = name,
                SerializerType = Raven.Serializer.SerializerType.NewtonsoftJson,
                ExchangeConfigurations = exchangeConfig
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
            if (dataObj != null)
            {
                errorMessage += Newtonsoft.Json.JsonConvert.SerializeObject(dataObj);
            }
            throw new Exception(errorMessage, ex);
        }
    }
}
