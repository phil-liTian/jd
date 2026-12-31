
using System.Configuration;

namespace Mc.Mall.Service
{
    /// <summary>
    /// 配置文件
    /// </summary>
    public class WebConfig
    {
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
        public static string SiteDomain_Login = ConfigurationManager.AppSettings["SiteDomain_Passport"];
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
        ///// <summary>
        ///// 项目版CMS站点地址（SiteDomain_CMS_XMB不存在时 Trim会导致所有WebConfig成员的方都出错）
        ///// </summary>
        //public static string SiteDomain_CMS_XMB = ConfigurationManager.AppSettings["SiteDomain_CMS_XMB"].Trim();

        /// <summary>
        /// CRM地址
        /// </summary>
        public static string SiteDomain_ClientUserMP = ConfigurationManager.AppSettings["SiteDomain_ClientUserMP"];

        /// <summary>
        /// Api
        /// </summary>
        public static string Mallcoo_API = ConfigurationManager.AppSettings["mallcoo_api"];

        /// <summary>
        /// 游戏
        /// </summary>
        public static string Lottery = ConfigurationManager.AppSettings["Lottery"];

        /// <summary>
        /// 游戏后台
        /// </summary>
        public static string SiteDomain_Lottery = ConfigurationManager.AppSettings["SiteDomain_Lottery"];

        /// <summary>
        /// pmsn站点
        /// </summary>
        public static string SiteDomain_PMSN = ConfigurationManager.AppSettings["SiteDomain_PMSN"];

        /// <summary>
        /// 团购后台
        /// </summary>
        public static string SiteDomain_Tuan = ConfigurationManager.AppSettings["SiteDomain_Tuan"];




        #region 轻应用站点
        ///// <summary>
        ///// 轻应用站点
        ///// </summary>
        //public static string SiteDomain_SPLapp = ConfigurationManager.AppSettings["SiteDomain_SPLapp"];
        ///// <summary>
        ///// 轻应用站点-我的
        ///// </summary>
        //public static readonly string SiteDomain_SPLappUserCenter = ConfigurationManager.AppSettings["SiteDomain_SPLappUserCenter"];

        ///// <summary>
        ///// 轻应用站点-停车场
        ///// </summary>
        //public static readonly string SiteDomain_SPLappPark = ConfigurationManager.AppSettings["SiteDomain_SPLappPark"];
        ///// <summary>
        ///// 轻应用站点-团购
        ///// </summary>
        //public static string SiteDomain_SPLappTuan = ConfigurationManager.AppSettings["SiteDomain_SPLappTuan"];
        ///// <summary>
        ///// 轻应用站点-电影
        ///// </summary>
        //public static string SiteDomain_SPLappMovie = ConfigurationManager.AppSettings["SiteDomain_SPLappMovie"];
        ///// <summary>
        ///// 轻应用站点-内容管理
        ///// </summary>
        //public static string SiteDomain_LappContent = ConfigurationManager.AppSettings["SiteDomain_LappContent"];

        ///// <summary>
        ///// 轻应用站点-标准版抽奖
        ///// </summary>
        //public static string SiteDomain_SPLuckDraw = ConfigurationManager.AppSettings["SiteDomain_SPLappLuckDraw"];

        #endregion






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
        /// 标准版轻应用网站地址
        /// </summary>
        public static string SPLapp = ConfigurationManager.AppSettings["SPLapp"];
        /// <summary>
        /// 轻应用站点-标准版抽奖
        /// </summary>
        public static string SiteDomain_SPLappLuckDraw = ConfigurationManager.AppSettings["SiteDomain_SPLappLuckDraw"];



    }
}