using Mc.MemberPro.BaseRepository;
using Raven.Rpc.HttpProtocol;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using ConfigurationManager = System.Configuration.ConfigurationManager;

namespace Mc.MemberPro.ClientApp.WebSite
{
    public class WebConfig
    {
        public static readonly string SystemID = "VIP_ClientApp";
        public static readonly string SystemName = "付费会员C端";

        #region 固定配置

        /// <summary>
        /// 配置系统环境类型（测试|0，预生产|1，生产|2，本地|10）-->
        /// </summary>
        public static readonly int EnvironmentType = Convert.ToInt32(Mallcoo.AspNetCore.ConfigurationManager.AppSettings.GetSection("Tracing").GetValue<string>("Environment"));

        /// <summary>
        /// 配置系统接口地址
        /// </summary>
        public static readonly string Service_Config = ConfigurationManager.AppSettings[nameof(Service_Config)];

        /// <summary>
        /// 站点关键字
        /// </summary>
        public const string WebSiteKey = "wsk_vip";

        #endregion

        /// <summary>
        /// 支付完成后跳转的url
        /// </summary>
        public static string CompletePay_Url { get { return ConfigurationManager.AppSettings[nameof(CompletePay_Url)]; } }

        /// <summary>
        /// 支付单过期时间（单位：分钟，最少 5 分钟）
        /// </summary>
        public static int Pay_ExpireMintues { get { return int.Parse(ConfigurationManager.AppSettings[nameof(Pay_ExpireMintues)]); } }

        /// <summary>
        /// 去支付页面
        /// </summary>
        public static string GoPay { get { return ConfigurationManager.AppSettings[nameof(GoPay)]; } }

        /// <summary>
        /// 付费会员首页模板
        /// </summary>
        public static string VIP_HomePage { get { return ConfigurationManager.AppSettings[nameof(VIP_HomePage)]; } }

        /// <summary>
        /// 用户中心接口服务
        /// </summary>
        public static string Service_User { get { return ConfigurationManager.AppSettings[nameof(Service_User)]; } }

        /// <summary>
        /// 支付中心服务
        /// </summary>
        public static string Service_Pay { get { return ConfigurationManager.AppSettings[nameof(Service_Pay)]; } }

        /// <summary>
        /// Common Service服务
        /// </summary>
        public static string Service_Common { get { return ConfigurationManager.AppSettings[nameof(Service_Common)]; } }

        /// <summary>
        /// 付费会员服务
        /// </summary>
        public static string Service_VIP { get { return ConfigurationManager.AppSettings[nameof(Service_VIP)]; } }

        /// <summary>
        /// 标准版商场基础信息服务
        /// </summary>
        public static string Service_Mall { get { return ConfigurationManager.AppSettings[nameof(Service_Mall)]; } }

        /// <summary>
        /// Kafka
        /// </summary>
        public static string TracingLogKafkaBroker { get { return ConfigurationManager.AppSettings[nameof(TracingLogKafkaBroker)]; } }

        /// <summary>
        /// 资格优惠服务
        /// </summary>
        public static string DiscountServiceUrl { get { return ConfigurationManager.AppSettings[nameof(DiscountServiceUrl)]; } }

        /// <summary>
        /// 优惠核心服务
        /// </summary>
        public static string Park_Discount { get { return ConfigurationManager.AppSettings[nameof(Park_Discount)]; } }

        /// <summary>
        /// 卡券系统接口服务
        /// </summary>
        public static string Service_Coupon_v2 { get { return ConfigurationManager.AppSettings[nameof(Service_Coupon_v2)]; } }
    }
}