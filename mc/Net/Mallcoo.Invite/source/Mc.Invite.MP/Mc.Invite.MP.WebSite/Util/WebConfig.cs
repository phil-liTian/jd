using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace Mc.Invite.MP.WebSite
{
    /// <summary>
    /// 配置文件
    /// </summary>
    public class WebConfig
    {

        private static bool? _IsPublished;
        /// <summary>
        /// 是否生产环境
        /// </summary>
        public static bool IsPublished
        {
            get
            {
                if (_IsPublished.HasValue)
                {
                    return _IsPublished.Value;
                }
                _IsPublished = bool.Parse(ConfigurationManager.AppSettings["IsPublished"]);
                return _IsPublished.Value;
            }
        }
        public static int AppID = 4;//项目版商场层
        /// <summary>
        /// 图片虚拟目录地址
        /// </summary>
        public static string DynamicImagePath = ConfigurationManager.AppSettings["DynamicImagePath"];
        /// <summary>
        /// 根图片文件夹
        /// </summary>
        public static string img_folder = ConfigurationManager.AppSettings["DynamicImgFolder"];
        /// <summary>
        /// 默认图片地址
        /// </summary>
        public static string DefaultSrc = ConfigurationManager.AppSettings["DynamicDefaultSrc"];
        /// <summary>
        /// 默认图片地址完整路径
        /// </summary>
        public static string DefaultSrcFullAddr = DynamicImagePath + img_folder + DefaultSrc;
        /// <summary>
        /// 默认图片地址2
        /// </summary>
        public static string DefaultSrc2 = ConfigurationManager.AppSettings["DynamicDefaultSrc2"];
        /// <summary>
        /// 当前站点地址
        /// </summary>
        public static string SiteDomain_Current = ConfigurationManager.AppSettings["SiteDomain_Current"];
        /// <summary>
        /// 基础信息
        /// </summary>
        public static string SiteDomain_MPAuth = ConfigurationManager.AppSettings["SiteDomain_MPAuth"];
        /// <summary>
        /// 用户身份站点地址
        /// </summary>
        public static string SiteDomain_CMSAuthService = ConfigurationManager.AppSettings["SiteDomain_CMSAuthService"];

        /// <summary>
        /// 登录站点地址
        /// </summary>
        public static string SiteDomain_Login = ConfigurationManager.AppSettings["SiteDomain_Passport"] + "Login";
        /// <summary>
        /// ClientUserService,CRM的Service
        /// </summary>
        public static string SiteDomain_ClientUserService = ConfigurationManager.AppSettings["SiteDomain_ClientUserService"];

        /// <summary>
        /// OpService
        /// </summary>
        public static string SiteDomain_OpService = ConfigurationManager.AppSettings["mallcoo_opservice"];
        /// <summary>
        /// 卡券服务
        /// </summary>
        public static string SiteDomain_CardVoucherService = ConfigurationManager.AppSettings["SiteDomain_CardVoucherService"];
        /// <summary>
        /// 卡券后台
        /// </summary>
        public static string SiteDomain_CardVoucherMP = ConfigurationManager.AppSettings["SiteDomain_CardVoucherMP"];

        /// <summary>
        /// CRM地址
        /// </summary>
        public static string SiteDomain_ClientUserMP = ConfigurationManager.AppSettings["SiteDomain_ClientUserMP"];

        /// <summary>
        /// 内容分类列表地址
        /// </summary>
        public static string ArticleCategoryListAddress = ConfigurationManager.AppSettings["ArticleCategoryListAddress"];

        /// <summary>
        /// 内容列表地址
        /// </summary>
        public static string ArticleListAddress = ConfigurationManager.AppSettings["ArticleListAddress"];

        /// <summary>
        /// 内容详情页地址
        /// </summary>
        public static string ArticleDetailAddress = ConfigurationManager.AppSettings["ArticleDetailAddress"];

        public static string SiteDomain_PMSN = ConfigurationManager.AppSettings["SiteDomain_PMSN"];

        /// <summary>
        /// 开放平台地址
        /// </summary>
        public static string OpenAPI = ConfigurationManager.AppSettings["OpenAPI"];

        /// <summary>
        /// 游戏接口地址
        /// </summary>
        public static string Site_Lottery = ConfigurationManager.AppSettings["Site_Lottery"];

        /// <summary>
        /// VUE标准版本站点地址
        /// </summary>
        public static string MpSiteUrl = ConfigurationManager.AppSettings["MpSiteUrl"];

        /// <summary>
        /// 定制活动报名地址
        /// </summary>
        public static string CustomActivityApplyAddress = ConfigurationManager.AppSettings["CustomActivityApplyAddress"];

        /// <summary>
        /// 定制打卡点地址
        /// </summary>
        public static string CustomClockInPointAddress = ConfigurationManager.AppSettings["CustomClockInPointAddress"];

        /// <summary>
        /// 运动云设备介绍页地址
        /// </summary>
        public static string CustomEquipmentAddress = ConfigurationManager.AppSettings["CustomEquipmentAddress"];

        /// <summary>
        /// 定制 接口地址
        /// </summary>
        public static string Custom_API_Address = ConfigurationManager.AppSettings["Custom_API"];

        /// <summary>
        /// 支付中心地址
        /// </summary>
        public static string PayCenter_WebUrl = ConfigurationManager.AppSettings["PayCenter_WebUrl"];

        /// <summary>
        /// PMSN 地址
        /// </summary>
        public static string SiteDomain_Pmsn = ConfigurationManager.AppSettings["SiteDomain_Pmsn"];
        /// <summary>
        /// 礼品地址
        /// </summary>
        public static string SiteDomain_Gift = ConfigurationManager.AppSettings["SiteDomain_Gift"];
        /// <summary>
        /// 用户管理MP地址
        /// </summary>
        public static string SiteDomain_User = ConfigurationManager.AppSettings["SiteDomain_User"];

        /// <summary>
        /// 标准页面域名
        /// </summary>
        public static string SiteDomain_MP= ConfigurationManager.AppSettings["SiteDomain_MP"];

        /// <summary>
        /// 第三方授权地址
        /// </summary>
        public static string IAuth_MP = ConfigurationManager.AppSettings["IAuth_MP"];
        /// <summary>
        /// h5端域名
        /// </summary>
        public static string SiteDomain_CustomM = ConfigurationManager.AppSettings["SiteDomain_CustomM"];

        /// <summary>
        /// 服务市场接口
        /// </summary>
        public static string Service_ServiceMarket = ConfigurationManager.AppSettings["Service_ServiceMarket"];
        /// <summary>
        /// 服务市场
        /// </summary>
        public static string SiteDomain_ServiceMarket = ConfigurationManager.AppSettings["SiteDomain_ServiceMarket"];

        /// <summary>
        /// 电商后台domain
        /// </summary>
        public static string SiteDomain_Shopping_MP = ConfigurationManager.AppSettings["SiteDomain_Shopping_MP"];
        /// <summary>
        /// 电商后台接口domain
        /// </summary>
        public static string SiteDomain_Shopping_MPAPI = ConfigurationManager.AppSettings["SiteDomain_Shopping_MPAPI"];
        /// <summary>
        /// 团购后台
        /// </summary>
        public static string SiteDomain_Tuan_MP= ConfigurationManager.AppSettings["SiteDomain_Tuan_MP"];
        /// <summary>
        /// 消息中心后台
        /// </summary>
        public static string SiteDomain_MessageCenter_MP = ConfigurationManager.AppSettings["SiteDomain_MessageCenter_MP"];
        /// <summary>
        /// 资源文件域名
        /// </summary>
        public static string SiteDomain_Res = ConfigurationManager.AppSettings["SiteDomain_Res"];
        /// <summary>
        /// 登录站点url地址 
        /// </summary>
        public static string SiteDomain_Passport= ConfigurationManager.AppSettings["SiteDomain_Passport"];

        /// <summary>
        /// 标准后台Res站点域名
        /// </summary>
        public static string SiteDomain_MP_Res = ConfigurationManager.AppSettings["SiteDomain_MP_Res"];

        /// <summary>
        /// 标准页面域名
        /// </summary>
        public static string Enterprise_Service = ConfigurationManager.AppSettings["Enterprise_Service"];

        /// <summary>
        /// 标准页面域名
        /// </summary>
        public static string EnterpriseBusinessCode = ConfigurationManager.AppSettings["EnterpriseBusinessCode"];

    }
}