using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.HostCore.Util
{
    public static class WebConfig
    {
        public static readonly string SystemID = "Mall_Service";
        public static readonly string SystemName = "商场服务接口";

        public static readonly string EnvironmentType = ConfigurationManager.AppSettings["EnvironmentType"];

        public static readonly string SiteDomain_CardVoucherService = ConfigurationManager.AppSettings["SiteDomain_CardVoucherService"];
        public static readonly string SiteDomain_CardVoucherService_v2 = ConfigurationManager.AppSettings["SiteDomain_CardVoucherService_v2"];


        public static readonly string SiteDomain_OPService = ConfigurationManager.AppSettings["SiteDomain_OPService"];

        public static readonly string PPLapp = ConfigurationManager.AppSettings["PPLapp"];
        public static readonly string Lottery2Lapp = ConfigurationManager.AppSettings["Lottery2Lapp"];
        public static readonly string SPLapp = ConfigurationManager.AppSettings["SPLapp"];

        /// <summary>
        /// ClientUserService,CRM的Service
        /// </summary>
        public static string SiteDomain_ClientUserService = ConfigurationManager.AppSettings["SiteDomain_ClientUserService"];
        /// <summary>
        /// 团购后台
        /// </summary>
        public static string SiteDomain_Tuan = ConfigurationManager.AppSettings["Service_Tuan"];

        /// <summary>
        /// 支付中心服务
        /// </summary>
        public static string SiteDomain_Pay = ConfigurationManager.AppSettings["Service_Pay"];

        public static string TracingLogKafkaBroker = ConfigurationManager.AppSettings["TracingLogKafkaBroker"];

        /// <summary>
        /// 消息中心
        /// </summary>
        public static string Service_MessageCenter = ConfigurationManager.AppSettings["Service_MessageCenter"];

        /// <summary>
        /// 消息队列发布订阅服务地址
        /// </summary>
        public static string RabbitMq_Connection_String = ConfigurationManager.AppSettings["RabbitMq_Connection_String"];

        /// <summary>
        /// Home前端
        /// </summary>
        public static string Site_MP_Home = ConfigurationManager.AppSettings["Site_MP_Home"];

        /// <summary>
        /// 活动优惠前端
        /// </summary>
        public static string SiteDomain_Hui = ConfigurationManager.AppSettings["SiteDomain_Hui"];

        /// <summary>
        /// 卡券地址
        /// </summary>
        public static string Site_MP_Coupon = ConfigurationManager.AppSettings[nameof(Site_MP_Coupon)];

        /// <summary>
        /// 猫管家发券消息推送详情跳转地址
        /// </summary>
        public static string SendCoupon_WXCallback_Url = ConfigurationManager.AppSettings[nameof(SendCoupon_WXCallback_Url)];
    }
}
