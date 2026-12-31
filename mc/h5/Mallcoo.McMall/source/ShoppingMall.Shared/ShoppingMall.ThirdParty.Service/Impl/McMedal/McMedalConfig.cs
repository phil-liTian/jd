using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.McMedal
{
    /// <summary>
    /// 勋章相关配置
    /// </summary>
   public static  class McMedalConfig
    {
        /// <summary>
        /// 接口baseutl
        /// </summary>
        public static string medal_url = ConfigurationManager.AppSettings["Madel_Service"];
    }
}
