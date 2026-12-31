using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute
{
    /// <summary>
    /// 电商分销 接口相关配置
    /// </summary>
    public static class ShoppingDistributeConfig
    {
        /// <summary>
        /// 接口baseutl
        /// </summary>
        public static string Base_Url = ConfigurationManager.AppSettings["ShoppingDistribute_Service"];
    }
}
