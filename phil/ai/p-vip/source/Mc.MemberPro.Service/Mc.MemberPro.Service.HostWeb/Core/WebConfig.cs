using Mc.MemberPro.BaseRepository;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.Tracing;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Web;

namespace Mc.MemberPro.Service.HostCore.Core
{
    /// <summary>
    /// 站点配置信息管理
    /// </summary>
    public class WebConfig
    {
        #region 固定配置

        public static readonly string SystemID = "VIP_Service";
        public static readonly string SystemName = "付费会员Service";

        /// <summary>
        /// 配置系统环境类型（测试|0，预生产|1，生产|2，本地|10）-->
        /// </summary>
        public static int EnvironmentType => int.Parse(Mallcoo.AspNetCore.ConfigurationManager.AppSettings.GetSection("Tracing").GetValue<string>("Environment"));

        #endregion

        /// <summary>
        /// 用户中心service地址
        /// </summary>
        public static string Service_User => Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_User)];

        /// <summary>
        /// 支付中心service地址
        /// </summary>
        public static string Service_Pay => Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Pay)];

        /// <summary>
        /// 销控服务
        /// </summary>
        public static string PMS_Service => Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(PMS_Service)];

        /// <summary>
        /// 支付单过期时间（单位：分钟，最少 5 分钟）
        /// </summary>
        public static int Pay_ExpireMintues => int.Parse(Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Pay_ExpireMintues)]);

        /// <summary>
        /// 付费会员模块在服务市场中的插件编号
        /// </summary>
        public static string PluginNo => Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(PluginNo)];

        /// <summary>
        /// Kafka
        /// </summary>
        public static string TracingLogKafkaBroker => Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(TracingLogKafkaBroker)];

        #region 身份认证风险控制
        /// <summary>
        /// 调用第三方实名认证，每用户上限
        /// </summary>
        public static int IdCardAuthen_PerUserCount => int.Parse(Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(IdCardAuthen_PerUserCount)]);
        /// <summary>
        /// 调用第三方实名认证，每商场一天上限
        /// </summary>
        public static int IdCardAuthen_PerDayMallCount => int.Parse(Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(IdCardAuthen_PerDayMallCount)]);

        #endregion

    }
}