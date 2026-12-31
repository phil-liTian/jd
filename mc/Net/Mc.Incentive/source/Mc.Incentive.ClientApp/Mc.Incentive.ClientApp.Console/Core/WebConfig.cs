using Mc.Config.Service.Client;
using Mc.Incentive.Repository;
using Raven.Rpc.HttpProtocol;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.ClientApp.Console.Core
{
    /// <summary>
    /// 配置信息管理
    /// </summary>
    public class WebConfig
    {
        #region 固定配置

        /// <summary>
        /// 系统ID
        /// </summary>
        public static readonly string SystemID = "Incentive_WebApp";

        /// <summary>
        /// 系统名称
        /// </summary>
        public static readonly string SystemName = "满赠系统C端";

        /// <summary>
        /// 配置系统环境类型（测试|0，预生产|1，生产|2，本地|10）-->
        /// </summary>
        public static readonly int EnvironmentType = Convert.ToInt32(ConfigurationManager.AppSettings[nameof(EnvironmentType)]);

        /// <summary>
        /// 配置系统接口地址
        /// </summary>
        public static readonly string Service_Config = ConfigurationManager.AppSettings[nameof(Service_Config)];

        #endregion

        #region 配置系统初始化的值

        /// <summary>
        /// OPService的接口服务
        /// </summary>
        public static string Service_OPService = string.Empty;

        /// <summary>
        /// 用户中心服务
        /// </summary>
        public static string Service_User = string.Empty;

        /// <summary>
        /// 卡券接口服务
        /// </summary>
        public static string Service_Coupon = string.Empty;

        /// <summary>
        /// 标准版lapp
        /// </summary>
        public static string Site_MP_Home = string.Empty;

        #endregion
    }
}
