using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace Mc.Coupon.Weixin.WebService.Core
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
        public static readonly string SystemID = "CouponWeixin_Service";

        /// <summary>
        /// 系统名称
        /// </summary>
        public static readonly string SystemName = "微信卡券服务接口";

        /// <summary>
        /// 配置系统环境类型（测试|0，预生产|1，生产|2，本地|10）-->
        /// </summary>
        private static int? environmentType;

        /// <summary>
        /// 配置系统环境类型（测试|0，预生产|1，生产|2，本地|10）-->
        /// </summary>
        public static int EnvironmentType
        {
            get
            {
                if (!environmentType.HasValue)
                {
                    environmentType = Convert.ToInt32(ConfigurationManager.AppSettings[nameof(EnvironmentType)]);
                }
                return environmentType.Value;
            }
        }


        #endregion

        internal static string TracingLogKafkaBroker = ConfigurationManager.AppSettings[nameof(TracingLogKafkaBroker)];
        /// <summary>
        /// 用户中心服务地址
        /// </summary>
        public static string Service_User = ConfigurationManager.AppSettings[nameof(Service_User)];
        /// <summary>
        /// 开放平台服务地址
        /// </summary>
        public static string Service_OpenPlatform = ConfigurationManager.AppSettings[nameof(Service_OpenPlatform)];
        /// <summary>
        /// 消息队列连接
        /// </summary>
        public static string RabbitMq_Connection_String = ConfigurationManager.AppSettings[nameof(RabbitMq_Connection_String)];
        /// <summary>
        /// 设置微信回调地址
        /// </summary>
        public static string Notify_Url = ConfigurationManager.AppSettings[nameof(Notify_Url)];

        /// <summary>
        /// 券中心服务地址
        /// </summary>
        public static string Service_CouponCenter = ConfigurationManager.AppSettings[nameof(Service_CouponCenter)];

        /// <summary>
        /// 清结算中心服务地址
        /// </summary>
        public static string Service_Settlement = ConfigurationManager.AppSettings[nameof(Service_Settlement)];

    }
}