namespace ShoppingMall.CMS.Service.HostWeb.Core
{
    /// <summary>
    /// WebConfig
    /// </summary>
    public partial class WebConfig
    {
        /// <summary>
        /// 系统ID
        /// </summary>
        public static readonly string SystemID = "ec_mpapi";

        /// <summary>
        /// 系统名称
        /// </summary>
        public static readonly string SystemName = "积分商城后台API";

        /// <summary>
        /// Kafka
        /// </summary>
        public static readonly string TracingLogKafkaBroker = System.Configuration.ConfigurationManager.AppSettings["TracingLogKafkaBroker"];

        /// <summary>
        /// 环境类型
        /// </summary>
        public static readonly string EnvironmentType = System.Configuration.ConfigurationManager.AppSettings["EnvironmentType"];

        /// <summary>
        /// CMS用户身份服务
        /// </summary>
        public static readonly string SiteDomain_CMSAuthService = System.Configuration.ConfigurationManager.AppSettings["SiteDomain_CMSAuthService"];

        /// <summary>
        /// 站点ID
        /// </summary>
        public static readonly string SiteID = System.Configuration.ConfigurationManager.AppSettings["SiteID"];

        /// <summary>
        /// 用户中心服务
        /// </summary>
        public static readonly string Service_User = System.Configuration.ConfigurationManager.AppSettings["Service_User"];

        /// <summary>
        /// 支付中心服务
        /// </summary>
        public static readonly string Service_PayCenter = System.Configuration.ConfigurationManager.AppSettings["Service_PayCenter"];

        /// <summary>
        ///  商城基础数据服务
        /// </summary>
        public static readonly string Service_Mall = System.Configuration.ConfigurationManager.AppSettings["Service_Mall"];

        /// <summary>
        /// 卡券客户端
        /// </summary>
        public static readonly string Service_Coupon2 = System.Configuration.ConfigurationManager.AppSettings["Service_Coupon2"];

        /// <summary>
        /// 优惠核心
        /// </summary>
        public static string PromotionServiceUrl = System.Configuration.ConfigurationManager.AppSettings["PromotionServiceUrl"];

        /// <summary>
        /// 电商内网shopping服务
        /// </summary>
        public static string ShoppingServiceUrl = System.Configuration.ConfigurationManager.AppSettings["ShoppingServiceUrl"];

        /// <summary>
        /// UniqueCode服务
        /// </summary>
        public static string UniqueCodeService = System.Configuration.ConfigurationManager.AppSettings["UniqueCodeService"];

        /// <summary>
        /// 三方会员服务地址
        /// </summary>
        public static string TrdMallCard = System.Configuration.ConfigurationManager.AppSettings["3rdMallCard"];



        #region Excel上传专用配置项

        /// <summary>
        /// 图片上传基础路径
        /// </summary>        
        public static readonly string Site_Upload = System.Configuration.ConfigurationManager.AppSettings[nameof(Site_Upload)];

        /// <summary>
        /// 猫酷上传文件路径完整路径
        /// </summary>
        //public static readonly string UploadUrl = ConfigurationManager.AppSettings[nameof(Site_Upload)] + "UpLoadFiles/UpLoadFile/";
        public static readonly string UploadUrl = System.Configuration.ConfigurationManager.AppSettings[nameof(Site_Upload)];

        /// <summary>
        /// 文件服务器的目录Key
        /// </summary>
        public static string UploadBaseKey => System.Configuration.ConfigurationManager.AppSettings[nameof(UploadBaseKey)];

        /// <summary>
        /// 每次导出数据到Excel的数量限制
        /// </summary>
        public static int Export_MaxCount => int.Parse(System.Configuration.ConfigurationManager.AppSettings[nameof(Export_MaxCount)]);

        /// <summary>
        /// 导出时间间隔（分钟）
        /// </summary>
        public static int Search_Minute => int.Parse(System.Configuration.ConfigurationManager.AppSettings[nameof(Search_Minute)]);

        #endregion

        #region 公共商品虚拟商户信息
        /// <summary>
        /// 公共商品虚拟商户信息-商户ID
        /// </summary>
        public static readonly long VirtulShopID = long.Parse(System.Configuration.ConfigurationManager.AppSettings[nameof(VirtulShopID)].ToString());
        /// <summary>
        /// 公共商品虚拟商户信息-商户名称  --使用公共方法获取
        /// </summary>
        //public static readonly string VirtulShopName = ConfigurationManager.AppSettings[nameof(VirtulShopName)];
        #endregion

        /// <summary>
        /// TSPAppID - Hangfire
        /// </summary>
        public static readonly string TSPAppID = System.Configuration.ConfigurationManager.AppSettings["TSP.AppID"];

        /// <summary>
        /// 维保 服务地址
        /// </summary>
        public static readonly string PMS_Service = System.Configuration.ConfigurationManager.AppSettings[nameof(PMS_Service)];

        /// <summary>
        /// 付费会员
        /// </summary>
        public static readonly string Service_Vip = System.Configuration.ConfigurationManager.AppSettings[nameof(Service_Vip)];

        /// <summary>
        /// Liteapp
        /// </summary>
        public static readonly string Service_Liteapp = System.Configuration.ConfigurationManager.AppSettings[nameof(Service_Liteapp)];

        /// <summary>
        /// C端接口地址
        /// </summary>
        public static readonly string Client_Base_Url = System.Configuration.ConfigurationManager.AppSettings[nameof(Client_Base_Url)];



        /// <summary>
        /// 酉无忌小程序APPID
        /// </summary>
        public static readonly string SDP_MiniAppID = System.Configuration.ConfigurationManager.AppSettings[nameof(SDP_MiniAppID)];

        /// <summary>
        /// 酉无忌品鉴会活动小程序码Url模板
        /// </summary>
        public static readonly string SDP_TastingAct_MiniAppUrl_Tamp = System.Configuration.ConfigurationManager.AppSettings[nameof(SDP_TastingAct_MiniAppUrl_Tamp)].Replace("[and]", "&");


        /// <summary>
        /// 新版mall serivce 接口
        /// </summary>

        public static string MC_MallService = System.Configuration.ConfigurationManager.AppSettings[nameof(MC_MallService)];

        /// <summary>
        /// 积分商城C端域名
        /// </summary>
        public static string SiteDoamin_Shopping_M = System.Configuration.ConfigurationManager.AppSettings[nameof(SiteDoamin_Shopping_M)];

    }
}
