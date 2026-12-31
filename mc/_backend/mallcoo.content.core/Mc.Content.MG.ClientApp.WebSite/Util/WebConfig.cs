using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Mallcoo.AspNetCore;
using ConfigurationManager = Mallcoo.AspNetCore.ConfigurationManager;

namespace Mc.Content.MG.ClientApp.WebSite.Util
{
    /// <summary>
    /// 配置文件
    /// </summary>
    public class WebConfig
    {
        public static readonly string SystemID = "mc-content-mg";
        public static readonly string SystemName = "猫管家销售数据";

        /// <summary>
        /// 配置环境
        /// </summary>
        public static string EnvironmentType
        {
            get
            {
                return ConfigurationManager.AppSettings["EnvironmentType"];
            }
        }





        /// <summary>
        /// 通用cookie域
        /// </summary>
        public static string CookieCommonDomain
        {
            get
            {
                switch (EnvironmentType)
                {
                    case "2":
                        return ".m-bms.cmsk1979.com";
                    case "1":
                        return ".m-p.mallcoo.cn";
                    default:
                        return ".m-t.mallcoo.cn";
                }
            }
        }


        public static string AcceptHost
        {
            get
            {
                switch (EnvironmentType)
                {
                    case "2":
                        return "m-bms.cmsk1979.com";
                    case "1":
                        return "m-p.mallcoo.cn";
                    default:
                        return "m-t.mallcoo.cn";
                }
            }
        }


        /// <summary>
        /// 项目版or标准版
        /// </summary>
        public static int AppID =2;//项目版商场层

        /// <summary>
        /// 当前站点
        /// </summary>
        public static int CurrentSiteID = 21; //

        /// <summary>
        /// 当前是否为生产环境。false为测试环境，true为生产环境 
        /// </summary>
        public static string IsPublished =ConfigurationManager.AppSettings["IsPublished"];


        /// <summary>
        /// 图片上传基础路径
        /// </summary>        
        public static readonly string UploadBasePath =ConfigurationManager.AppSettings["UploadBasePath"];
        /// <summary>
        /// 虚拟目录地址
        /// </summary>
        public static string DynamicImagePath =ConfigurationManager.AppSettings["DynamicImagePath"];

        /// <summary>
        /// 图片上上传路径
        /// </summary>
        public static string Site_UploadFolder =ConfigurationManager.AppSettings["Site_UploadFolder"];

        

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
        /// MP站点地址
        /// </summary>
        public static string SiteDomain_MP = ConfigurationManager.AppSettings["SiteDomain_MP"];
        /// <summary>
        /// 团购服务
        /// </summary>
        public static string Tuan_Service = ConfigurationManager.AppSettings["Tuan_Service"];

        /// <summary>
        /// 配置中心
        /// </summary>
        public static string Site_Config = ConfigurationManager.AppSettings["Site_Config"];
        /// <summary>
        /// JS基础路径
        /// </summary>        
        public static string Site_JSBasePath = ConfigurationManager.AppSettings["Site_JSBasePath"];

        /// <summary>
        /// 服务市场
        /// </summary>
        public static readonly string SiteDomain_ServiceMarketService = ConfigurationManager.AppSettings["SiteDomain_ServiceMarketService"];
        /// <summary>
        /// 销售数据服务市场ID
        /// </summary>
        public static string SM_SalesId = ConfigurationManager.AppSettings["SM_Sales"];

        /// <summary>
        /// Content Service
        /// </summary>
        public static readonly string SiteDomain_ContentService = ConfigurationManager.AppSettings["SiteDomain_ContentService"];


        /// <summary>
        /// 公共静态资源库
        /// </summary>
        public static string _siteDomain_Res = ConfigurationManager.AppSettings["SiteDomain_Res"];

        /// <summary>
        /// Service_BI
        /// </summary>
        public static readonly string Service_BI = ConfigurationManager.AppSettings["Service_BI"];
        /// <summary>
        /// Service_OpenAPI_BI
        /// </summary>
        public static readonly string Service_OpenAPI_BI = ConfigurationManager.AppSettings["Service_OpenAPI_BI"];

        /// <summary>
        /// Service_Park
        /// </summary>
        public static readonly string Service_Park = ConfigurationManager.AppSettings["Service_Park"];

        /// <summary>
        /// Service_Consume
        /// </summary>
        public static readonly string Service_Consume = ConfigurationManager.AppSettings["Service_Consume"];

        /// <summary>
        /// 消费积分
        /// </summary>
        public static readonly string SiteDomain_Oam = ConfigurationManager.AppSettings["SiteDomain_Oam"];


    }
}