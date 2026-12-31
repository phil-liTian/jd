using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Business.BusinessCommon
{
    /// <summary>
    /// WebConfig配置字段
    /// </summary>
    public class AppConfig
    {
        /// <summary>
        /// 默认头像地址
        /// </summary>
        public static string DefaultAvatar = System.Configuration.ConfigurationManager.AppSettings["DefaultAvatar"];

        /// <summary>
        /// 虚拟目录地址
        /// </summary>
        public static string DynamicImagePath = System.Configuration.ConfigurationManager.AppSettings["DynamicImagePath"];
    }
}
