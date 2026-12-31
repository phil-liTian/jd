using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RefreshData.Core
{
    /// <summary>
    /// 站点配置信息管理
    /// </summary>
    public class WebConfig
    {
        /// <summary>
        /// 用户中心接口服务
        /// </summary>
        public static string Service_User { get { return ConfigurationManager.AppSettings[nameof(Service_User)]; } }
    }
}
