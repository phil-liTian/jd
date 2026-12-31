using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.McOpenService
{
    /// <summary>
    /// open service 配置文件
    /// </summary>
    public static class McOpenServiceConfig
    {
        /// <summary>
        /// 接口baseutl
        /// </summary>
        public static string mcOpen_url = ConfigurationManager.AppSettings["McOpen_Service"];
    }
}
