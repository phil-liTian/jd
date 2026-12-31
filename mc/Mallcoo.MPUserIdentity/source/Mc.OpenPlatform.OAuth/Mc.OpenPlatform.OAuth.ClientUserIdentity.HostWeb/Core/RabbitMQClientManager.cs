using RabbitMQ.Client.Helper;
using System.Configuration;

namespace Mc.OpenPlatform.OAuth.ClientUserIdentity.HostWeb.Core
{
    /// <summary>
    /// 消息队列配置
    /// </summary>
    public class RabbitMQClientManager
    {
        private static readonly string hostName = ConfigurationManager.AppSettings["RabbitMQHostName"];
        private static readonly string password = "1234qwer";

        /// <summary>
        /// 初始化消息队列
        /// </summary>
        public static RabbitMQClientHelper rabbitMQClientHelper = RabbitMQClientHelper.GetInstance(hostName, password, 10000);
    }
}