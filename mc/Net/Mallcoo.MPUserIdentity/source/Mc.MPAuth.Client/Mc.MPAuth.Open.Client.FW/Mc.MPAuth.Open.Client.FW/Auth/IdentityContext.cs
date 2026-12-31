using Mc.MPAuth.Open.ContractModel;

namespace Mc.MPAuth.Open.Client.FW.Auth
{
    /// <summary>
    /// 用户信息上下文
    /// </summary>
    public class IdentityContext
    {
        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }
        /// <summary>
        /// 集团名称
        /// </summary>
        public string GroupName { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 是否为集团平台
        /// </summary>
        public bool IsGroupPlatform { get; set; }
        /// <summary>
        /// 是否为商场平台
        /// </summary>
        public bool IsMallPlatform { get; set; }
        /// <summary>
        /// 是否为商场平台
        /// </summary>
        public bool IsShopPlatform { get; set; }
        /// <summary>
        /// 登录用户信息
        /// </summary>
        public CMSUserSModel CMSUser { get; set; }

    }

}
