namespace Mc.ClientUser.BatchBonusService.HostApi
{
    public static class Config
    {
        public static readonly string SystemID = "ClientUser_BatchBonus_Service_Hangfire";
        public static readonly string SystemName = "用户中心批量积分API_HF";
        public static readonly string EnvironmentType = System.Configuration.ConfigurationManager.AppSettings["EnvironmentType"];
        /// <summary>
        /// 卡夫卡消息队列地址
        /// </summary>
        public static readonly string TracingLogKafkaBroker = System.Configuration.ConfigurationManager.AppSettings[nameof(TracingLogKafkaBroker)];
    }
}
