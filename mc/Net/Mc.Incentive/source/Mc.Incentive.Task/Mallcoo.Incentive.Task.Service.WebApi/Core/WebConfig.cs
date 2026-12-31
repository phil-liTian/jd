using ConfigurationManager = System.Configuration.ConfigurationManager;

namespace Mc.Incentive.Task.Service.HostWeb.Core
{
    public class WebConfig
    {
        /// <summary>
        /// 系统ID
        /// </summary>
        public static readonly string SystemID = "tp.incentvie.task";

        /// <summary>
        /// 系统名称
        /// </summary>
        public static readonly string SystemName = "满赠任务站点";

        /// <summary>
        /// Kafka
        /// </summary>
        public static readonly string TracingLogKafkaBroker = ConfigurationManager.AppSettings["TracingLogKafkaBroker"];

        /// <summary>
        /// 环境类型
        /// </summary>
        public static readonly string EnvironmentType = ConfigurationManager.AppSettings["EnvironmentType"];

        /// <summary>
        /// 用户中心
        /// </summary>

        public static readonly string User_Service = ConfigurationManager.AppSettings["User_Service"];

        /// <summary>
        /// 满赠客户端
        /// </summary>
        public static readonly string Incentive_Service = ConfigurationManager.AppSettings["Incentive_Service"];

        /// <summary>
        /// CMS用户身份服务
        /// </summary>
        public static readonly string Service_MPAuth = ConfigurationManager.AppSettings["Service_MPAuth"];


        /// <summary>
        /// 消息中心2.0
        /// </summary>

        public static readonly string Service_MessageCenter2 = ConfigurationManager.AppSettings["Service_MessageCenter2"];
    }
}