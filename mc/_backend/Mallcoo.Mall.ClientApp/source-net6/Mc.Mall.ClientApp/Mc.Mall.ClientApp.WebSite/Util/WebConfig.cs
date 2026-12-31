using Mc.Mobile.WebSite.Util;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Xml;

namespace Mc.Mall.ClientApp.WebSite
{
    /// <summary>
    /// 配置文件
    /// </summary>
    public class WebConfig
    {
        public static readonly string SystemID = "Mall_WebApp";
        public static readonly string SystemName = "商场WebApp";

        /// <summary>
        /// 数据加密Key
        /// </summary>
        public static readonly string PwdKey = "y.@3f%*x";

        ///// <summary>
        ///// 根路径
        ///// </summary>
        //public static readonly string RootUrl = ConfigurationManager.AppSettings["RootUrl"];

        //public static readonly string RootUrl_Lapp_Standard = "home";

        //public static readonly string RootUrl_User = "user";

        /// <summary>
        /// SiteDomain_UserCenter_API
        /// </summary>
        public static string SiteDomain_UserCenter_API = SiteCommon.DomainFormat(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_UserCenter_API"]);

        /// <summary>
        /// 内容管理API
        /// </summary>
        public static string SiteDomain_Content_API = SiteCommon.DomainFormat(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Content_API"]);
        /// <summary>
        /// 餐饮API
        /// </summary>
        public static string SiteDomain_Catering_API = SiteCommon.DomainFormat(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Catering_API"]);
        /// <summary>
        /// 餐饮C端
        /// </summary>
        public static string SiteDomain_Catering = SiteCommon.DomainFormat(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Catering"]);

        /// <summary>
        /// 用户中心ClientUserService的Api基本路径
        /// </summary>
        public static string SiteDomain_ClientUser_Service = SiteCommon.DomainFormat(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_ClientUser_Service"]);

        /// <summary>
        /// 卡券接口地址
        /// </summary>
        public static readonly string SiteDomain_Coupon_Service = SiteCommon.DomainFormat(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Coupon_Service"]);


        /// <summary>
        /// 卡券接口地址2.0
        /// </summary>
        public static readonly string SiteDomain_Coupon_Service_v2 = SiteCommon.DomainFormat(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Coupon_Service_v2"]);


        /// <summary>
        /// 过期券的查询天数
        /// </summary>
        public static readonly int CouponVerdueCount = Convert.ToInt32(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["CouponVerdueCount"]);

        /// <summary>
        /// 地图website
        /// </summary>
        public static string SiteDomain_Map = SiteCommon.DomainFormat(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Map"]);

        /// <summary>
        /// 停车场
        /// </summary>
        public static string SiteDomain_Park = SiteCommon.DomainFormat(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Park"]);

        /// <summary>
        /// 电影 Website
        /// </summary>
        //public static string SiteDomain_Movie = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["SiteDomain_Movie"]);

        /// <summary>
        /// 电影 API
        /// </summary>
        //public static string SiteDomain_Movie_API = SiteCommon.DomainFormat(ConfigurationManager.AppSettings["SiteDomain_Movie_API"]);

        /// <summary>
        ///团购
        /// </summary>
        public static string SiteDomain_Tuan = SiteCommon.DomainFormat(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Tuan"]);
        /// <summary>
        /// 优惠
        /// </summary>
        public static string SiteDomain_Promotion= SiteCommon.DomainFormat(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Promotion"]); 

        /// <summary>
        /// Custom API
        /// </summary>
        public static string SiteDomain_Custom_API = SiteCommon.DomainFormat(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Custom_API"]);

        /// <summary>
        /// Coupon API
        /// </summary>
        public static string SiteCouponCoupon_API = SiteCommon.DomainFormat(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteCouponCoupon_API"]);

        /// <summary>
        /// 站点关键字
        /// </summary>
        public const string WebSiteKey = "wsk_home";

        /// <summary>
        /// 猫酷微信开放平台-第三方平台AppId
        /// </summary>
        public static readonly string OpenAppId = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["OpenAppId"];

        /// <summary>
        /// OpService 服务
        /// </summary>
        public static readonly string Service_OPService = SiteCommon.DomainFormat(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Service_OPService"]);

        /// <summary>
        /// MallService 服务
        /// </summary>
        public static readonly string Service_MallService = SiteCommon.DomainFormat(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Service_MallService"]);

        /// <summary>
        /// Service_LotteryService 服务
        /// </summary>
        public static readonly string Service_LotteryService = SiteCommon.DomainFormat(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Service_LotteryService"]);

        /// <summary>
        /// lottery 前端
        /// </summary>
        public static readonly string SiteDomain_Lottery = SiteCommon.DomainFormat(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Lottery"]);

        /// <summary>
        /// CommonService 服务
        /// </summary>
        public static readonly string Common_Service = SiteCommon.DomainFormat(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Common_Service"]);


        /// <summary>
        /// 补齐http协议头
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        public static string ProtocolFormat(string url)
        {
            if (url.StartsWith("//"))
            {
                url = "http:" + url;
            }
            return url;
        }

        /// <summary>
        /// Api地址
        /// </summary>
        public static string MallcooAPI = SiteCommon.DomainFormat(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["MallcooAPI"]);
        
        /// <summary>
        /// 券包地址
        /// </summary>
        public static string MyCoupon = SiteCommon.DomainFormat(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["MyCoupon"]);

        /// <summary>
        /// j集团券包地址
        /// </summary>
        public static string Mycustom = SiteCommon.DomainFormat(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Mycustom"]);

        /// <summary>
        /// 卡夫卡消息队列地址
        /// </summary>
        public static readonly string TracingLogKafkaBroker = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(TracingLogKafkaBroker)];
        /// <summary>
        /// 付费会员
        /// </summary>
        public static string SiteDomain_MemberPlus = SiteCommon.DomainFormat(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_MemberPlus"]);
    }
}