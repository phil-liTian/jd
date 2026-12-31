using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.AuthService.Client.Auth
{
    /// <summary>
    /// 
    /// </summary>
    public class IdentityContext
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 是否为商场平台
        /// </summary>
        public bool IsMallPlatform { get; set; }

        /// <summary>
        /// 是否为商户平台
        /// </summary>
        public bool IsShopPlatform { get; set; }
        /// <summary>
        /// 是否为集团平台
        /// </summary>
        public bool IsGroupPlatform { get; set; }
        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }
        /// <summary>
        /// 集团名称
        /// </summary>
        public string GroupName { get; set; }
        /// <summary>
        /// 子集团ID
        /// </summary>
        public long SubGroupID { get; set; }
        /// <summary>
        /// 子集团名称
        /// </summary>
        public string SubGroupName { get; set; }
        /// <summary>
        /// 登录用户信息
        /// </summary>
        public ContractModel.CMSUserSModel CMSUser { get; set; }

    }

}
