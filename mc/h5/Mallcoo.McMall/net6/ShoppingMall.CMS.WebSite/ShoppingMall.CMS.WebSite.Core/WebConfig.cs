using System.Configuration;

namespace ShoppingMall.CMS.WebSite.Core
{
    public static class WebConfig
    {

        /// <summary>
        /// 站点ID
        /// </summary>
        public static readonly string SiteID = ConfigurationManager.AppSettings["SiteID"].ToString();

        /// <summary>
        /// 图片上传基础路径
        /// </summary>        
        public static readonly string UploadBasePath = ConfigurationManager.AppSettings["UploadBasePath"];
        /// <summary>
        /// 虚拟目录地址
        /// </summary>
        public static readonly string DynamicImagePath = ConfigurationManager.AppSettings["DynamicImagePath"];

        /// <summary>
        /// 当前站点url地址
        /// </summary>
        public static readonly string SiteDomain = ConfigurationManager.AppSettings["SiteDomain"].ToString();

        /// <summary>
        /// 用户中心service站点地址
        /// </summary>
        public static readonly string Service_User = ConfigurationManager.AppSettings["Service_User"].ToString();

        /// <summary>
        /// 付费会员接口服务
        /// </summary>
        public static string Service_Vip => ConfigurationManager.AppSettings[nameof(Service_Vip)];

        /// <summary>
        /// 标准版后台站点地址
        /// </summary>
        public static string Site_MP => ConfigurationManager.AppSettings[nameof(Site_MP)];

        /// <summary>
        /// 支付中心后台地址
        /// </summary>
        public static string SiteUrl_PayCenterMP => ConfigurationManager.AppSettings[nameof(SiteUrl_PayCenterMP)];

        /// <summary>
        /// 标准版商场基础信息服务
        /// </summary>
        public static string Service_Mall => ConfigurationManager.AppSettings[nameof(Service_Mall)];

        /// <summary>
        /// CMS服务
        /// </summary>
        public static readonly string SiteDomain_CMSService = ConfigurationManager.AppSettings["SiteDomain_CMSService"].ToString();

        /// <summary>
        /// CMS用户身份服务
        /// </summary>
        public static readonly string SiteDomain_CMSAuthService = ConfigurationManager.AppSettings["SiteDomain_CMSAuthService"].ToString();

        /// <summary>
        /// CMS用户登录站点
        /// </summary>
        public static readonly string SiteDomain_CMSAuthWebSite = ConfigurationManager.AppSettings["SiteDomain_CMSAuthWebSite"].ToString();

        /// <summary>
        /// 权限站点
        /// </summary>
        public static readonly string SiteDomain_PMSN = ConfigurationManager.AppSettings["SiteDomain_PMSN"].ToString();
        /// <summary>
        /// 用户授权地址
        /// </summary>
        public static readonly string AcceptUrl = SiteDomain_CMSAuthWebSite + "Home/AcceptCode";

        /// <summary>
        /// 用户登录地址
        /// </summary>
        public static readonly string LoginUrl = SiteDomain_CMSAuthWebSite + "login";

        /// <summary>
        /// 积分商城C端域名
        /// </summary>
        public static readonly string SiteDoamin_Shopping_M = ConfigurationManager.AppSettings[nameof(SiteDoamin_Shopping_M)];

        #region 公共商品虚拟商户信息
        /// <summary>
        /// 公共商品虚拟商户信息-商户ID
        /// </summary>
        public static readonly long VirtulShopID = int.Parse(ConfigurationManager.AppSettings[nameof(VirtulShopID)]);
        /// <summary>
        /// 公共商品虚拟商户信息-商户名称
        /// </summary>
        public static readonly string VirtulShopName = ConfigurationManager.AppSettings[nameof(VirtulShopName)];
        #endregion
        /// <summary>
        /// mp后台卡券选择控件地址
        /// </summary>
        public static readonly string CouponControl = ConfigurationManager.AppSettings[nameof(CouponControl)];

        #region 视频上传相关

        /// <summary>
        /// 视频上传基础路径
        /// </summary>
        public static readonly string VideoUploadBasePath = ConfigurationManager.AppSettings[nameof(VideoUploadBasePath)];
        /// <summary>
        /// 视频虚拟目录地址
        /// </summary>
        public static readonly string DynamicVideoPath = ConfigurationManager.AppSettings[nameof(DynamicVideoPath)];
        #endregion

        public static readonly string TransferMp = ConfigurationManager.AppSettings[nameof(TransferMp)];

        /// <summary>
        /// 使用昂捷商场ID（TODO：临时处理，用于新增商品时，将此商场的商品全部置为昂捷的商品类型，二期会删除）
        /// </summary>
        //public static long RMIS_MallID = int.Parse(ConfigurationManager.AppSettings[nameof(RMIS_MallID)]);

        #region 是否资源压缩

        private static bool? isAssetsCompress = null;
        /// <summary>
        /// 是否资源压缩
        /// </summary>
        public static bool IsAssetsCompress
        {
            get
            {
                if (!isAssetsCompress.HasValue)
                {
                    try
                    {
                        isAssetsCompress = bool.Parse(ConfigurationManager.AppSettings["IsAssetsCompress"]);
                    }
                    catch
                    {
                        isAssetsCompress = false;
                    }
                }

                return isAssetsCompress.Value;
            }
        }

        #endregion


        /// <summary>
        /// 销控
        /// </summary>
        public static readonly string PMS_Service = ConfigurationManager.AppSettings[nameof(PMS_Service)];

        /// <summary>
        /// 资源服务
        /// </summary>
        public static readonly string Res_Service = ConfigurationManager.AppSettings[nameof(Res_Service)];


        /// <summary>
        /// 电商项目 销控 code
        /// </summary>
        public  const  string PMS_CheckMaint = "XTSCShoppingMall";


        /// <summary>
        /// 酉无忌 寄语合成图地址
        /// </summary>
        public static readonly string CBase_Url = ConfigurationManager.AppSettings[nameof(CBase_Url)];

        /// <summary>
        /// 酉无忌品鉴会活动复制链接Url模板
        /// </summary>
        public static readonly string SDP_TastingAct_MiniAppUrl_Tamp = ConfigurationManager.AppSettings[nameof(SDP_TastingAct_MiniAppUrl_Tamp)];

        /// <summary>
        /// mp res资源站点
        /// </summary>
        public static readonly string Mp_Res_Site = ConfigurationManager.AppSettings[nameof(Mp_Res_Site)];

        /// <summary>
        /// mp 商户外部账户ID配置
        /// </summary>
        public static readonly string Mc_Open = ConfigurationManager.AppSettings[nameof(Mc_Open)];


        /// <summary>
        /// 前端js版本
        /// </summary>
        public static readonly string JS_VERSION = "20251120";

        public static readonly string Site_Domain= ConfigurationManager.AppSettings[nameof(Site_Domain)];
    }
}
