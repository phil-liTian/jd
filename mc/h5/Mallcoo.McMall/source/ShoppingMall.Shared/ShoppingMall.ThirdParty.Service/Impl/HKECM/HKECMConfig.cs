using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.HKECM
{
    /// <summary>
    /// 海库ECM配置
    /// </summary>
    public class HKECMConfig
    {
        /// <summary>
        /// 账号
        /// </summary>
        public static string USER_ID = ConfigurationManager.AppSettings["HK_USER_ID"];

        /// <summary>
        /// 密码
        /// </summary>
        public static string PASSWORD = ConfigurationManager.AppSettings["HK_PASSWORD"];

        /// <summary>
        /// 接口baseurl
        /// </summary>
        public static string HK_ECM_URL = ConfigurationManager.AppSettings["HK_ECM_URL"];
    }
}
