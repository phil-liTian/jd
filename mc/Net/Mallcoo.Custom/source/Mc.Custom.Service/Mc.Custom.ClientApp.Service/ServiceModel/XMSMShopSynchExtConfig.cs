using System.Collections.Generic;

namespace Mc.Custom.ClientApp.Service.ServiceModel
{
    /// <summary>
    /// 厦门SM商户同步扩展配置信息
    /// </summary>
    public class XMSMShopSynchExtConfig
    {
        /// <summary>
        /// 
        /// </summary>
        public XMSMShopSynchExtConfig()
        {
            mallCode = new List<Block>();
            mallExtConfig = new List<mallExtConfig>();
        }
        /// <summary>
        /// 需同步的商场信息
        /// </summary>
        public List<mallExtConfig> mallExtConfig { get; set; }
        /// <summary>
        /// 是否开启
        /// </summary>
        public bool isOpen { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public string beginTime { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<Block> mallCode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public long devID { get; set; }
    }

    /// <summary>
    /// 需同步商场信息
    /// </summary>
    public class mallExtConfig
    {
        /// <summary>
        /// 商场后台mallID
        /// </summary>
        public long mallID { get; set; }
        /// <summary>
        /// 私有crm mallID
        /// </summary>
        public long crmMallID { get; set; }
    }

    public class Block
    {
        public string mallCode { get; set; }
        public string blockID { get; set; }
    }
}
