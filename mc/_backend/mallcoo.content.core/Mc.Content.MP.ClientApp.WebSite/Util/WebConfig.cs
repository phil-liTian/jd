using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Content.MP.WebSite.Util
{
    /// <summary>
    /// 配置文件
    /// </summary>
    public class WebConfig
    {
        public static readonly string SystemID = "mc-content-mp";
        public static readonly string SystemName = "内容管理MP";

        /// <summary>
        /// 配置环境
        /// </summary>
        public static string EnvironmentType
        {
            get
            {
                return Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"];
            }
        }

        public static int AppID = 2;//项目版商场层

        /// <summary>
        /// 图片虚拟目录地址
        /// </summary>
        public static string DynamicImagePath = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["DynamicImagePath"];
        /// <summary>
        /// 根图片文件夹
        /// </summary>
        public static string img_folder = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["DynamicImgFolder"];
        /// <summary>
        /// 默认图片地址
        /// </summary>
        public static string DefaultSrc = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["DynamicDefaultSrc"];
        /// <summary>
        /// 默认图片地址完整路径
        /// </summary>
        public static string DefaultSrcFullAddr = DynamicImagePath + img_folder + DefaultSrc;
        /// <summary>
        /// 默认图片地址2
        /// </summary>
        public static string DefaultSrc2 = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["DynamicDefaultSrc2"];
        /// <summary>
        /// 当前站点地址
        /// </summary>
        public static string SiteDomain_Current = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Current"];
        /// <summary>
        /// 基础信息
        /// </summary>
        public static string SiteDomain_MPAuth = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_MPAuth"];
        /// <summary>
        /// 用户身份站点地址
        /// </summary>
        public static string SiteDomain_CMSAuthService = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_CMSAuthService"];

        /// <summary>
        /// 登录站点地址
        /// </summary>
        public static string SiteDomain_Login = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Passport"] + "Login";
        /// <summary>
        /// 登录站点地址
        /// </summary>
        public static string SiteDomain_Passport = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Passport"];
        /// <summary>
        /// ClientUserService,CRM的Service
        /// </summary>
        public static string SiteDomain_ClientUserService = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_ClientUserService"];

        /// <summary>
        /// OpService
        /// </summary>
        public static string SiteDomain_OpService = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["mallcoo_opservice"];
        /// <summary>
        /// 卡券服务
        /// </summary>
        public static string SiteDomain_CardVoucherService = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_CardVoucherService"];
        /// <summary>
        /// 卡券后台
        /// </summary>
        public static string SiteDomain_CardVoucherMP = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_CardVoucherMP"];

        /// <summary>
        /// CRM地址
        /// </summary>
        public static string SiteDomain_ClientUserMP = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_ClientUserMP"];

        /// <summary>
        /// 内容分类列表地址
        /// </summary>
        public static string ArticleCategoryListAddress = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["ArticleCategoryListAddress"];

        /// <summary>
        /// 内容列表地址
        /// </summary>
        public static string ArticleListAddress = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["ArticleListAddress"];

        /// <summary>
        /// 内容详情页地址
        /// </summary>
        public static string ArticleDetailAddress = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["ArticleDetailAddress"];

        /// <summary>
        /// MP站点地址
        /// </summary>
        public static string SiteDomain_MP = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_MP"];
        /// <summary>
        /// 团购服务
        /// </summary>
        public static string Tuan_Service = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Tuan_Service"];
        /// <summary>
        /// 服务市场接口
        /// </summary>
        public static string Service_ServiceMarket = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Service_ServiceMarket"];
        /// <summary>
        /// 服务市场
        /// </summary>
        public static string SiteDomain_ServiceMarket = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_ServiceMarket"];

        /// <summary>
        /// 后台用户
        /// </summary>
        public static string SiteDomain_PMSN = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_PMSN"];
        /// <summary>
        /// 资源站点
        /// </summary>
        public static string SiteDomain_Res = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Res"];
        /// <summary>
        /// 资源站点
        /// </summary>
        public static string SiteDomain_I0 = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_I0"];

        /// <summary>
        /// tracingkafka链接地址
        /// </summary>
        public static string TracingLogKafkaBroker = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["TracingLogKafkaBroker"];

        /// <summary>
        /// 优惠核心
        /// </summary>
        public static string Site_Commpage = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Site_Commpage"];
        /// <summary>
        /// 优惠核心Service
        /// </summary>
        public static string ParkDiscount_Service = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["ParkDiscount_Service"];
        /// <summary>
        /// 优惠核心场景ID
        /// </summary>
        public static string Commpage_SceneID_Mask = "151";//SceneType.Preferential
        /// <summary>
        /// 优惠核心业务类型[优惠]
        /// </summary>
        public static string Commpage_BusiType = "7";//BusiType.BusiType.Discount 
        /// <summary>
        /// 优惠核心场景ID
        /// </summary>
        public static string Commpage_SceneID_Float = "152";//SceneType.Preferential
        /// <summary>
        /// 优惠核心业务类型[活动]
        /// </summary>
        public static string Commpage_BusiType_Activity = "5";//BusiType.BusiType.Activity 
        /// <summary>
        /// 刷数据前端地址
        /// </summary>
        public static string Refresh_Url = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Refresh_Url"];
        /// <summary>
        /// BI CDP 域名
        /// </summary>
        public static string CDP_MP_BIUrl= Mallcoo.AspNetCore.ConfigurationManager.AppSettings["CDP_MP_BIUrl"];
        public static string CorsUrls = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["CorsUrls"];
    }
}