namespace Mc.Custom.ClientApp.Service.ContractModel.CSJM
{
    /// <summary>
    /// 
    /// </summary>
    public class JMCleanupBonusExtModel
    {
        /// <summary>
        /// 
        /// </summary>
        public JMCleanupBonusExtModel()
        {
            isOpen = false;
            addressUrl = "";
            title = "";
        }
        /// <summary>
        /// 功能开关
        /// </summary>
        public bool isOpen { get; set; }
        /// <summary>
        /// 地址URL
        /// </summary>
        public string addressUrl { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string title { get; set; }
    }
}
