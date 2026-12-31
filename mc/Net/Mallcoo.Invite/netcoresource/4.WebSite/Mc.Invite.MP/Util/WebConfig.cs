namespace Mc.Invite.MP.Util
{
    /// <summary>
    /// 配置文件
    /// </summary>
    public class WebConfig
    {
       
        public static int AppID = 4;//项目版商场层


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
        /// 当前站点地址
        /// </summary>
        public static string SiteDomain_Current = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Current"];
        public static string SiteDomain_OACurrent = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_OACurrent"];
        public static string SiteDomain_OA = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_OA"];
        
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

        public static string SiteDomain_PMSN = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_PMSN"];

        /// <summary>
        /// 开放平台地址
        /// </summary>
        public static string OpenAPI = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["OpenAPI"];

        /// <summary>
        /// 游戏接口地址
        /// </summary>
        public static string Site_Lottery = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Site_Lottery"];

        /// <summary>
        /// VUE标准版本站点地址
        /// </summary>
        public static string MpSiteUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["MpSiteUrl"];

        /// <summary>
        /// 定制活动报名地址
        /// </summary>
        public static string CustomActivityApplyAddress = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["CustomActivityApplyAddress"];

        /// <summary>
        /// 定制打卡点地址
        /// </summary>
        public static string CustomClockInPointAddress = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["CustomClockInPointAddress"];

        /// <summary>
        /// 运动云设备介绍页地址
        /// </summary>
        public static string CustomEquipmentAddress = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["CustomEquipmentAddress"];

        /// <summary>
        /// 定制 接口地址
        /// </summary>
        public static string Custom_API_Address = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Custom_API"];

        /// <summary>
        /// 支付中心地址
        /// </summary>
        public static string PayCenter_WebUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["PayCenter_WebUrl"];

        /// <summary>
        /// PMSN 地址
        /// </summary>
        public static string SiteDomain_Pmsn = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Pmsn"];
        /// <summary>
        /// 礼品地址
        /// </summary>
        public static string SiteDomain_Gift = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Gift"];
        /// <summary>
        /// 用户管理MP地址
        /// </summary>
        public static string SiteDomain_User = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_User"];

        /// <summary>
        /// 标准页面域名
        /// </summary>
        public static string SiteDomain_MP = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_MP"];

        /// <summary>
        /// 第三方授权地址
        /// </summary>
        public static string IAuth_MP = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["IAuth_MP"];
        /// <summary>
        /// h5端域名
        /// </summary>
        public static string SiteDomain_CustomM = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_CustomM"];

        /// <summary>
        /// 服务市场接口
        /// </summary>
        public static string Service_ServiceMarket = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Service_ServiceMarket"];
        /// <summary>
        /// 服务市场
        /// </summary>
        public static string SiteDomain_ServiceMarket = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_ServiceMarket"];

        /// <summary>
        /// 电商后台domain
        /// </summary>
        public static string SiteDomain_Shopping_MP = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Shopping_MP"];
        /// <summary>
        /// 电商后台接口domain
        /// </summary>
        public static string SiteDomain_Shopping_MPAPI = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Shopping_MPAPI"];
        /// <summary>
        /// 团购后台
        /// </summary>
        public static string SiteDomain_Tuan_MP = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Tuan_MP"];
        /// <summary>
        /// 消息中心后台
        /// </summary>
        public static string SiteDomain_MessageCenter_MP = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_MessageCenter_MP"];
        /// <summary>
        /// 资源文件域名
        /// </summary>
        public static string SiteDomain_Res = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Res"];
        /// <summary>
        /// 登录站点url地址 
        /// </summary>
        public static string SiteDomain_Passport = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Passport"];

        /// <summary>
        /// 标准后台Res站点域名
        /// </summary>
        public static string SiteDomain_MP_Res = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_MP_Res"];

        /// <summary>
        /// 标准页面域名
        /// </summary>
        public static string Enterprise_Service = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Enterprise_Service"];

        /// <summary>
        /// 标准页面域名
        /// </summary>
        public static string EnterpriseBusinessCode = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnterpriseBusinessCode"];

        public static string UserHostAddress = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["UserHostAddress"];

        /// <summary>
        /// 基础资源host
        /// </summary>
        public static string AssetsHost = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["AssetsHost"];

        public static string SiteDomain_Home_API = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Home_API"];
        public static string UploadBasePath = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["UploadBasePath"];
        public static string SiteDomain_MGJ = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_MGJ"];
        public static string SiteDomain_MGJ_Home = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_MGJ_Home"];
        public static string SiteDomain_MGJ_Login = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_MGJ_Login"] + "Login";
        public static string SiteDomain_MGJ_MCLogin = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_MGJ_Login"] + "mcLogin";
        public static string WebSiteKey_OA = "wsk_oa";
    }
}
