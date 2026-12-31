namespace Mc.ClientUser.MallCardSNSService.HostApi
{
    public static class Config
    {
        public static readonly string SystemID = "ClientUser_MallCardSNS_Service_Hangfire";
        public static readonly string SystemName = "用户中心SNS平台会员同步服务Hangfire版";
        public static readonly string EnvironmentType = System.Configuration.ConfigurationManager.AppSettings["EnvironmentType"];
        /// <summary>
        /// 卡夫卡消息队列地址
        /// </summary>
        public static readonly string TracingLogKafkaBroker = System.Configuration.ConfigurationManager.AppSettings[nameof(TracingLogKafkaBroker)];
    }
}
