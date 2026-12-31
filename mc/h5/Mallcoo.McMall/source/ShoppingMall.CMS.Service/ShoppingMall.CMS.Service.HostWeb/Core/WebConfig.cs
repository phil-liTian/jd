using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
        public static readonly string TracingLogKafkaBroker = ConfigurationManager.AppSettings["TracingLogKafkaBroker"];

        /// <summary>
        /// 环境类型
        /// </summary>
        public static readonly string EnvironmentType = ConfigurationManager.AppSettings["EnvironmentType"];

        /// <summary>
        /// CMS用户身份服务
        /// </summary>
        public static readonly string SiteDomain_CMSAuthService = ConfigurationManager.AppSettings["SiteDomain_CMSAuthService"].ToString();

        /// <summary>
        /// 站点ID
        /// </summary>
        public static readonly string SiteID = ConfigurationManager.AppSettings["SiteID"].ToString();

        /// <summary>
        /// 用户中心服务
        /// </summary>
        public static readonly string Service_User = ConfigurationManager.AppSettings["Service_User"].ToString();

        /// <summary>
        /// 支付中心服务
        /// </summary>
        public static readonly string Service_PayCenter = ConfigurationManager.AppSettings["Service_PayCenter"].ToString();

        /// <summary>
        ///  商城基础数据服务
        /// </summary>
        public static readonly string Service_Mall = ConfigurationManager.AppSettings["Service_Mall"].ToString();

        /// <summary>
        /// 卡券客户端
        /// </summary>
        public static readonly string Service_Coupon2 = ConfigurationManager.AppSettings["Service_Coupon2"].ToString();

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
        public static string TrdMallCard = ConfigurationManager.AppSettings["3rdMallCard"];



        #region Excel上传专用配置项

        /// <summary>
        /// 图片上传基础路径
        /// </summary>        
        public static readonly string Site_Upload = ConfigurationManager.AppSettings[nameof(Site_Upload)];

        /// <summary>
        /// 猫酷上传文件路径完整路径
        /// </summary>
        //public static readonly string UploadUrl = ConfigurationManager.AppSettings[nameof(Site_Upload)] + "UpLoadFiles/UpLoadFile/";
        public static readonly string UploadUrl = ConfigurationManager.AppSettings[nameof(Site_Upload)];

        /// <summary>
        /// 文件服务器的目录Key
        /// </summary>
        public static string UploadBaseKey => ConfigurationManager.AppSettings[nameof(UploadBaseKey)];

        /// <summary>
        /// 每次导出数据到Excel的数量限制
        /// </summary>
        public static int Export_MaxCount => int.Parse(ConfigurationManager.AppSettings[nameof(Export_MaxCount)]);

        #endregion

        #region 公共商品虚拟商户信息
        /// <summary>
        /// 公共商品虚拟商户信息-商户ID
        /// </summary>
        public static readonly long VirtulShopID = int.Parse(ConfigurationManager.AppSettings[nameof(VirtulShopID)]);
        /// <summary>
        /// 公共商品虚拟商户信息-商户名称  --使用公共方法获取
        /// </summary>
        //public static readonly string VirtulShopName = ConfigurationManager.AppSettings[nameof(VirtulShopName)];
        #endregion

        /// <summary>
        /// TSPAppID - Hangfire
        /// </summary>
        public static readonly string TSPAppID = ConfigurationManager.AppSettings["TSP.AppID"].ToString();

        /// <summary>
        /// 维保 服务地址
        /// </summary>
        public static readonly string PMS_Service = ConfigurationManager.AppSettings[nameof(PMS_Service)];

        /// <summary>
        /// 付费会员
        /// </summary>
        public static readonly string Service_Vip = ConfigurationManager.AppSettings[nameof(Service_Vip)];

        /// <summary>
        /// Liteapp
        /// </summary>
        public static readonly string Service_Liteapp = ConfigurationManager.AppSettings[nameof(Service_Liteapp)];

        /// <summary>
        /// C端接口地址
        /// </summary>
        public static readonly string Client_Base_Url = ConfigurationManager.AppSettings[nameof(Client_Base_Url)];



        /// <summary>
        /// 酉无忌小程序APPID
        /// </summary>
        public static readonly string SDP_MiniAppID = ConfigurationManager.AppSettings[nameof(SDP_MiniAppID)];

        /// <summary>
        /// 酉无忌品鉴会活动小程序码Url模板
        /// </summary>
        public static readonly string SDP_TastingAct_MiniAppUrl_Tamp = ConfigurationManager.AppSettings[nameof(SDP_TastingAct_MiniAppUrl_Tamp)].Replace("[and]","&");


        /// <summary>
        /// 新版mall serivce 接口
        /// </summary>

        public static string MC_MallService = ConfigurationManager.AppSettings[nameof(MC_MallService)];

        /// <summary>
        /// 积分商城C端域名
        /// </summary>
        public static string SiteDoamin_Shopping_M = ConfigurationManager.AppSettings[nameof(SiteDoamin_Shopping_M)];

    }
}
