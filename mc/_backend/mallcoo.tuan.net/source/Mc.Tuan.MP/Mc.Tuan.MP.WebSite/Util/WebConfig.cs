namespace Mc.Tuan.MP.WebSite.Util
{
    public class WebConfig
    {

        public static readonly string SystemID = "Tuan_MP";
        public static readonly string SystemName = "团购后台";

        public static readonly string EnvironmentType = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(EnvironmentType)];

        /// <summary>
        /// 当前站点ID
        /// </summary>
        public static readonly int CurrentSiteID = 13;

        /// <summary>
        /// 当前站点
        /// </summary>
        public static string SiteDomain = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain"];

        /// <summary>
        /// 登录地址
        /// </summary>
        public static string Site_Passport = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Site_Passport"];

        /// <summary>
        /// 用户身份服务
        /// </summary>
        public static string Service_MPAuth = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Service_MPAuth"];

        /// <summary>
        /// 支付中心服务
        /// </summary>
        public static string Service_PayCenter = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Service_PayCenter"];

        /// <summary>
        /// 统一菜单
        /// </summary>
        public static string Site_Config = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Site_Config"];

        /// <summary>
        /// JS基础路径
        /// </summary>     
        public static string Site_JSBasePath = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Site_JSBasePath"];

        /// <summary>
        /// MPJS基础路径
        /// </summary>     
        public static string Site_MpJSBasePath = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Site_MpJSBasePath"];

        /// <summary>
        /// 虚拟目录地址
        /// </summary>
        public static string Site_i1 = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Site_i1"];

        /// <summary>
        /// 图片上传基础路径
        /// </summary> 
        public static string Site_Upload = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Site_Upload"];

        /// <summary>
        /// 卡券地址
        /// </summary> 
        public static string SiteDomain_CardVoucherMP = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_CardVoucherMP"];
        
        /// <summary>
        /// 会员服务
        /// </summary> 
        public static string Service_ClientUserMP = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Service_ClientUserMP"];

        /// <summary>
        /// 内容管理后台地址
        /// </summary>
        public static string WebSite_ContentMP = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_ContentMP"];

        /// <summary>
        /// 服务市场服务地址
        /// </summary>
        public static string SiteDomain_ServiceMarketService = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_ServiceMarketService"];
        /// <summary>
        /// 支付中心管理后台地址
        /// </summary>
        public static string SiteDomain_PayCenter = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_PayCenter"];

        /// <summary>
        /// 团购商品链接复制地址
        /// </summary>
        public static string TuanDetail_LinkUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["TuanDetail_LinkUrl"];

        /// <summary>
        /// 资源站点地址
        /// </summary>
        public static string SiteDomain_Res = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Res"];

        /// <summary>
        /// PMSN后台
        /// </summary>
        public static string SiteDomain_PMSN = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_PMSN"];
        /// <summary>
        /// MP站点地址
        /// </summary>
        public static string SiteDomain_MP = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_MP"];

        /// <summary>
        /// 卡券核销配置地址
        /// </summary>
        public static string CouponVerificateConfig_LinkUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["CouponVerificateConfig_LinkUrl"];
    }
}