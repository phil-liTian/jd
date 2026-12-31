using ConfigurationManager = System.Configuration.ConfigurationManager;

namespace Mc.ClientUser.MP.HostApi
{
    /// <summary>
    /// 配置文件
    /// </summary>
    public class WebConfig
    {
        public static readonly string SystemID = "User_MPAPI";
        public static readonly string SystemName = "User_MPAPI";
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
        /// AuthDomain
        /// </summary>
        public static string AuthDomain= ConfigurationManager.AppSettings["AuthDomain"];

        /// <summary>
        /// 根图片文件夹
        /// </summary>
        public static string img_folder = ConfigurationManager.AppSettings["DynamicImgFolder"];
        /// <summary>
        /// 根图片文件夹
        /// </summary>
        public static string file_folder = ConfigurationManager.AppSettings["DynamicFileFolder"];
        /// <summary>
        /// 默认图片地址
        /// </summary>
        public static string DefaultSrc = ConfigurationManager.AppSettings["DynamicDefaultSrc"];

        /// <summary>
        /// 默认图片地址2
        /// </summary>
        public static string DefaultSrc2 = ConfigurationManager.AppSettings["DynamicDefaultSrc2"];

        /// <summary>
        /// 虚拟目录地址
        /// </summary>
        public static readonly string DynamicImagePath = ConfigurationManager.AppSettings["DynamicImagePath"];
        /// <summary>
        /// 当前站点地址
        /// </summary>
        public static string SiteDomain_Current = ConfigurationManager.AppSettings["SiteDomain_Current"];
        /// <summary>
        /// MP静态资源地址
        /// </summary>
        public static string SiteDomain_MPStatic = ConfigurationManager.AppSettings["SiteDomain_MPStatic"];
        /// <summary>
        /// 登录站点地址
        /// </summary>
        public static string SiteDomain_Login = ConfigurationManager.AppSettings["SiteDomain_Passport"] + "Login";

        /// <summary>
        /// 用户身份站点地址
        /// </summary>
        public static string SiteDomain_CMSAuthService = ConfigurationManager.AppSettings["SiteDomain_CMSAuthService"];
        /// <summary>
        /// 用户中心服务
        /// </summary>
        public static string SiteDomain_UserCenterSevice = ConfigurationManager.AppSettings["mallcoo_user"];

        /// <summary>
        /// 基础信息
        /// </summary>
        public static string SiteDomain_MPAuth = ConfigurationManager.AppSettings["SiteDomain_MPAuth"];
        /// <summary>
        /// 卡券服务
        /// </summary>
        public static string SiteDomain_CardVoucherService = ConfigurationManager.AppSettings["SiteDomain_CardVoucherService"];
        /// <summary>
        /// 卡券后台
        /// </summary>
        public static string SiteDomain_CardVoucherMP = ConfigurationManager.AppSettings["SiteDomain_CardVoucherMP"];
        /// <summary>
        /// 礼品后台
        /// </summary>
        public static string SiteDomain_GiftMP = ConfigurationManager.AppSettings["SiteDomain_GiftMP"];
        /// <summary>
        /// 消息中心服务
        /// </summary>
        public static string SiteDomain_MessageSevice = ConfigurationManager.AppSettings["Service_MessageCenter"];

        /// <summary>
        /// 抽奖api
        /// </summary>
        public static string SiteDomain_LotteryApi = ConfigurationManager.AppSettings["Api_Lottery"];


        /// <summary>
        /// Mp后台
        /// </summary>
        public static string SiteDomain_MallMp = ConfigurationManager.AppSettings["SiteDomain_MallMp"];

        /// <summary>
        /// CRM Mp后台
        /// </summary>
        public static string SiteDomain_CRMMp = ConfigurationManager.AppSettings["SiteDomain_CRMMp"];
        /// <summary>
        /// OSS URL
        /// </summary>
        public static string Site_Upload = ConfigurationManager.AppSettings["UploadBasePath"];
        /// <summary>
        /// OSS URL
        /// </summary>
        public static string Site_Oss = ConfigurationManager.AppSettings["OssUrl"];
        /// <summary>
        /// OSS URL
        /// </summary>
        public static string SiteDomain_OSS = ConfigurationManager.AppSettings["SiteDomain_OSS"];

        /// <summary>
        /// OSS文件上传目录
        /// </summary>
        public static string UploadFile_OSS = ConfigurationManager.AppSettings["UploadFile_OSS"];

        /// <summary>
        /// OSS文件下载URL
        /// </summary>
        public static string DownloadUrl_OSS = ConfigurationManager.AppSettings["DownloadUrl_OSS"];
        /// <summary>
        /// PMSN
        /// </summary>
        public static string SiteDomain_PmsnMp = ConfigurationManager.AppSettings["SiteDomain_PmsnMp"];
        /// <summary>
        /// Mall Service
        /// </summary>
        public static string SiteDomain_MallService = ConfigurationManager.AppSettings["SiteDomain_MallService"];

        /// <summary>
        /// BI api
        /// </summary>
        public static string SiteDomain_BIApi = ConfigurationManager.AppSettings["Api_BI"];
        public static string SecretKey_BI = ConfigurationManager.AppSettings["SecretKey_BI"];
        public static string MallcooCode_CRM = ConfigurationManager.AppSettings["MallcooCode_CRM"];
        public static string ThirdCode_CRM = ConfigurationManager.AppSettings["ThirdCode_CRM"];
        public static int AppID = 0;//平台

        public static string SiteDomain_BIMp = ConfigurationManager.AppSettings["SiteDomain_BIMp"];
        /// <summary>
        /// Opservice API
        /// </summary>
        public static string SiteDomain_OpService= ConfigurationManager.AppSettings["SiteDomain_OpService"];
         /// <summary>
        /// CMXservice API
        /// </summary>
        public static string SiteDomain_CMXService= ConfigurationManager.AppSettings["SiteDomain_CMXService"];
        /// <summary>
        /// MemberProService API
        /// </summary>
        public static string SiteDomain_MemberProService = ConfigurationManager.AppSettings["SiteDomain_MemberProService"];
        /// <summary>
        ///PMSService
        /// </summary>
        public static string SiteDomain_PMSService = ConfigurationManager.AppSettings["SiteDomain_PMSService"];
        /// <summary>
        /// res
        /// </summary>
        public static string SiteDomain_Res = ConfigurationManager.AppSettings["SiteDomain_Res"];
        /// <summary>
        /// 登录站点地址(新菜单使用)
        /// </summary>
        public static string SiteDomain_Passport = ConfigurationManager.AppSettings["SiteDomain_Passport"];
        /// <summary>
        /// MPRes
        /// </summary>
        public static string SiteDomain_MPRes = ConfigurationManager.AppSettings["SiteDomain_MPRes"];
        /// <summary>
        /// CRM Saas Mp后台
        /// </summary>
        public static string SiteDomain_CRMSaasMp = ConfigurationManager.AppSettings["SiteDomain_CRMSaasMp"];
        /// <summary>
        /// 当前站点地址-导出消费小票时使用
        /// </summary>
        public static string SiteDomain_Current_ExportPhoto = ConfigurationManager.AppSettings["SiteDomain_Current_ExportPhoto"];
        /// <summary>
        /// 根图片文件夹
        /// </summary>
        public static string UploadBaseUrlPath = ConfigurationManager.AppSettings["UploadBaseUrlPath"];

        /// <summary>
        /// 开放平台文档地址
        /// </summary>
        public static string Docs_Url = ConfigurationManager.AppSettings["Docs_Url"];

        /// <summary>
        /// 申请商场的过期天数
        /// </summary>
        public static int ExpireDays
        {
            get
            {
                int day = 0;
                string strDay = ConfigurationManager.AppSettings["ExpireDays"];
                if (int.TryParse(strDay, out day))
                {
                    return day >= 0 ? day : 0;
                }
                else
                {
                    //默认20天
                    return 20;
                }
            }
        }
    }
}
