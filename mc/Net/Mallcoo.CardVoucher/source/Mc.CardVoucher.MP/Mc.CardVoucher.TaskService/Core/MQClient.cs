using Raven.Message.RabbitMQ;
using Raven.Message.RabbitMQ.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TaskService.Core
{
    /// <summary>
    /// 消息队列客户端
    /// </summary>
    public class MQClient
    {
        /// <summary>
        /// RabbitMQ默认的客户端名
        /// </summary>
        public const string Name = "Coupon";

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

            return ClientFactory.Create(new Raven.Message.RabbitMQ.Configuration.ClientConfiguration()
            {
                Uri = connectionString,
                Name = name,
                SerializerType = Raven.Serializer.SerializerType.NewtonsoftJson,
            }, new Log());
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

    public class Log : ILog
    {
        public void LogDebug(string info, object dataObj)
        {
            //Mc.Log.Log4Helper.GetInstance.Debug(info);
        }

        public void LogError(string errorMessage, Exception ex, object dataObj)
        {
            Mallcoo.Extensions.NLogFactory.Instance.Info(errorMessage + "【" + ex.ToString() + "】");
        }
    }
}
