using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.EnterpriseWX
{
    /// <summary>
    /// 企业微信接口配置
    /// </summary>
    public static class EnterpriseWXConfig
    {
        /// <summary>
        /// 接口baseutl
        /// </summary>
        public static string Base_Url = ConfigurationManager.AppSettings["EnterpriseWX_Service"];
    }
}
