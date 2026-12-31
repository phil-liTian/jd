using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingERP
{
    /// <summary>
    /// 电商ERP 接口相关配置
    /// </summary>
    public static class ShoppingERPConfig
    {
        /// <summary>
        /// 接口baseutl
        /// </summary>
        public static string EPR_Url = ConfigurationManager.AppSettings["ShoppingERP_Service"];
    }
}
