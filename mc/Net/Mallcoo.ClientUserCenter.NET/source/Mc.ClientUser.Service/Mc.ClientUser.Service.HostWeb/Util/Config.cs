namespace Mc.ClientUser.Service.HostWeb.Util
{
    public static class Config
    {
        public static readonly string SystemID = "ClientUser_Service";
        public static readonly string SystemName = "用户中心服务";
        public static readonly string EnvironmentType = System.Configuration.ConfigurationManager.AppSettings["EnvironmentType"];
        /// <summary>
        /// 卡夫卡消息队列地址
        /// </summary>
        public static readonly string TracingLogKafkaBroker = System.Configuration.ConfigurationManager.AppSettings[nameof(TracingLogKafkaBroker)];
    }
}
