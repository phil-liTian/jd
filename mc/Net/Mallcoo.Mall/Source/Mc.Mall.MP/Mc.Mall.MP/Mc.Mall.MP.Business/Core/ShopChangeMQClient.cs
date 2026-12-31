using Raven.Message.RabbitMQ;
using Raven.Message.RabbitMQ.Abstract;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Business.Core
{
    /// <summary>
    /// 商户变更消息队列客户端
    /// </summary>
    public class ShopChangeMQClient
    {
        /// <summary>
        /// RabbitMQ默认的客户端名
        /// </summary>
        public const string Name = "ShopChange";

        private const string QUNEUE_NAME = "Shop.Change.Record";
        private const string RouteKey = "Shop.Change.RouteKey";
        private const string Exchange = "Shop.Change.Notify";
        
        /// <summary>
        /// 单例实例
        /// </summary>
        private static IRabbitClient _instance;
        
        /// <summary>
        /// 线程锁对象
        /// </summary>
        private static readonly object _lockObj = new object();

        /// <summary>
        /// 获取RabbitMQ客户端
        /// </summary>
        /// <param name="connectionString">连接地址</param>
        /// <param name="name">客户端名称</param>
        /// <returns></returns>
        public static IRabbitClient GetClient(string connectionString, string name)
        {
            if (string.IsNullOrEmpty(name)) { name = Name; }

            if (_instance == null)
            {
                lock (_lockObj)
                {
                    if (_instance == null)
                    {
                        _instance = ClientFactory.Create(new Raven.Message.RabbitMQ.Configuration.ClientConfiguration()
                        {
                            Uri = ConfigurationManager.AppSettings[connectionString],
                            Name = name,
                            SerializerType = Raven.Serializer.SerializerType.NewtonsoftJson,
                        });
                    }
                }
            }
            return _instance;
        }

        /// <summary>
        /// 获取RabbitMQ客户端
        /// </summary>
        /// <param name="name">客户端名称</param>
        /// <returns></returns>
        public static IRabbitClient GetClient(string name)
        {
            return GetClient("RabbitMq_Connection_String", name);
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
        /// 发布商户变更事件
        /// </summary>
        /// <typeparam name="T">商户变更数据类型</typeparam>
        /// <param name="t">商户变更数据</param>
        /// <returns>是否发布成功</returns>
        public static bool Publish<T>(T t)
        {
            return GetClient().Publish(t, RouteKey, Exchange);
        }

        /// <summary>
        /// 发布商户状态变更事件
        /// </summary>
        /// <param name="shopId">商户ID</param>
        /// <param name="mallId">商场ID</param>
        /// <param name="status">变更后的状态</param>
        /// <param name="operator">操作人</param>
        /// <returns>是否发布成功</returns>
        public static bool PublishStatusChange(long shopId, long mallId, int status, string @operator)
        {
            var data = new
            {
                ShopId = shopId,
                MallId = mallId,
                Status = status,
                Operator = @operator,
                ChangeTime = DateTime.Now
            };

            //return Publish(data);
            return true;//先注释掉，等电商对接好了再上线
        }

        /// <summary>
        /// 发布商户信息变更事件
        /// </summary>
        /// <param name="shopId">商户ID</param>
        /// <param name="mallId">商场ID</param>
        /// <param name="changeType">变更类型</param>
        /// <param name="changeContent">变更内容</param>
        /// <param name="operator">操作人</param>
        /// <returns>是否发布成功</returns>
        public static bool PublishInfoChange(long shopId, long mallId, string changeType, object changeContent, string @operator)
        {
            var data = new
            {
                ShopId = shopId,
                MallId = mallId,
                ChangeType = changeType,
                ChangeContent = changeContent,
                Operator = @operator,
                ChangeTime = DateTime.Now
            };

            //return Publish(data);
            return true;//先注释掉，等电商对接好了再上线
        }
    }
}