using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Xml;
using HttpContext = System.Web.HttpContext;

namespace Mc.CatCoupon.MP.WebSite.Core
{
    /// <summary>
    /// 配置信息管理
    /// </summary>
    public class WebConfig
    {
        #region 固定配置

        /// <summary>
        /// 配置系统环境类型（测试|0，预生产|1，生产|2，本地|10）-->
        /// </summary>
        public static readonly int EnvironmentType = Convert.ToInt32(Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(EnvironmentType)]);

        public static string TracingLogKafkaBroker = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(TracingLogKafkaBroker)];
        /// <summary>
        /// 配置系统接口地址
        /// </summary>
        public static readonly string Service_Config = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Config)];

        public static string Site_Coupon = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Site_Coupon)];

        public static string Site_Coupon_Whole = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Site_Coupon_Whole)];

        #endregion

        /// <summary>
        /// 加载的地址(接口地址，随时变更)
        /// </summary>
        public static string loadUrl = string.Empty;

        /// <summary>
        /// 当前站点地址
        /// </summary>
        public static string Site_CatCoupon = string.Empty;

        /// <summary>
        /// CMS用户身份服务
        /// </summary>
        public static string Service_MPAuth = string.Empty;

        /// <summary>
        /// 单点登录地址
        /// </summary>
        public static string Site_Passport = string.Empty;

        /// <summary>
        /// 授权中心
        /// </summary>
        public static string Site_PMSN = string.Empty;

        /// <summary>
        /// OpService
        /// </summary>
        public static string Service_OPService = string.Empty;
        
        /// <summary>
        /// JS基础路径
        /// </summary>        
        public static string Site_JSBasePath = string.Empty;

        /// <summary>
        /// JS基础路径2
        /// </summary>
        public static string Site_JSBasePath2 = string.Empty;

        /// <summary>
        /// 图片上传基础路径
        /// </summary>        
        public static string Site_Upload = string.Empty;

        /// <summary>
        /// 猫酷上传文件路径完整路径
        /// </summary>
        public static string UploadUrl { get; private set; }

        /// <summary>
        /// 虚拟目录地址
        /// </summary>
        public static string Site_i1 = string.Empty;

        /// <summary>
        /// 配置中心
        /// </summary>
        public static string Site_Config = string.Empty;
       
        /// <summary>
        /// 用户中心ClientUserService的Api基本路径
        /// </summary>
        public static string Service_User = string.Empty;


        /// <summary>
        ///小程序Service的基本路径
        /// </summary>
        public static string Service_LiteApp = string.Empty;


        /// <summary>
        //消息中心Service的基本路径
        /// </summary>
        public static string Service_MessageCenter = string.Empty;


        #region 获取API接口数据

        /// <summary>
        /// 抽奖前端(获取API接口数据)
        /// </summary>
        public static string Site_Lottery = string.Empty;

        /// <summary>
        /// 卡券客户端
        /// </summary>
        public static string Service_Coupon2 = string.Empty;

        #endregion

        /// <summary>
        /// 根图片文件夹
        /// </summary>
        public static string img_folder = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["DynamicImgFolder"];

        /// <summary>
        /// 默认图片地址
        /// </summary>
        public static string DefaultSrc = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["DynamicDefaultSrc"];

        /// <summary>
        /// 导出时间间隔
        /// </summary>
        public static string Search_Minute = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Search_Minute"];
        
        public static string DownloadCenterUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Site_DownloadCenter"];


        /// <summary>
        /// 资源站点地址
        /// </summary>
        public static string SiteDomain_Res = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Res"];
        /// <summary>
        /// MP站点地址
        /// </summary>
        public static string SiteDomain_MP = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_MP"];

        #region 返回首页

        /// <summary>
        /// 返回首页
        /// </summary>
        /// <returns></returns>
        public static RedirectResult GotoError(int? id = 1, string msg = "")
        {
            string err = "对不起，该页面无法访问！";
            if (id.HasValue)
            {
                switch (id.Value)
                {
                    case 1:
                        err = "你无权访问该页面！";
                        break;
                    case 2:
                        err = "参数错误！";
                        break;
                    case 3:
                        err = "暂未开通该功能，请联系客服人员开通！";
                        break;
                    default:
                        break;
                }
            }
            return new RedirectResult(string.Format("/home/error?msg={0}", WebUtility.UrlEncode(!string.IsNullOrEmpty(msg) ? msg : err)));
        }

        #endregion

        #region 获取需要跨域的HOST集合

        /// <summary>
        /// 获取需要跨域的HOST集合
        /// </summary>
        public static XmlNodeList GetCrossDomainHosts()
        {
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(System.Web.HttpContext.Current.Server.MapPath("~/App_Data/Host.xml")); //加载xml  
            return xmlDoc.SelectNodes("Hosts/Host"); //xml节点的路径
        }

        #endregion

        #region 初始化

        /// <summary>
        /// 初始化
        /// </summary>
        public static void Init()
        {

            #region
            //if (EnvironmentType != 10)
            //{
            //    //初始化配置系统接口
            //    ConfigAPIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_Config));
            //    //配置文件存储路径
            //    var configPath = "D:\\SystemConfig\\catcoupon.mp.mallcoo.cn";
            //    //创建文件夹
            //    Mc.Web.Util.FileHelper.CreateAFolder(configPath);
            //    //设置配置文件地址
            //    ConfigAPIClient.FileAddress = configPath + "\\config.json";

            //    //获取配置信息
            //    var data = ConfigAPIClient.GetInstance.GetByType(new Config.ContractModel.DTO.Config.GetByTypeParam() { type = (Config.Enum.SettingType)EnvironmentType });
            //    if (data.Code == Config.Code.Code.Success)
            //    {
            //        ConfigItem = data.Data;
            //        //Site_CatCoupon = ConfigItem.ContainsKey("Site_CatCoupon") ? ConfigItem["Site_CatCoupon"] : string.Empty;
            //        Service_MPAuth = ConfigItem.ContainsKey(nameof(Service_MPAuth)) ? ConfigItem[nameof(Service_MPAuth)] : string.Empty;
            //        Site_Passport = ConfigItem.ContainsKey(nameof(Site_Passport)) ? ConfigItem[nameof(Site_Passport)] : string.Empty;
            //        Site_PMSN = ConfigItem.ContainsKey(nameof(Site_PMSN)) ? ConfigItem[nameof(Site_PMSN)] : string.Empty;
            //        Service_OPService = ConfigItem.ContainsKey(nameof(Service_OPService)) ? ConfigItem[nameof(Service_OPService)] : string.Empty;
            //        Site_JSBasePath = ConfigItem.ContainsKey(nameof(Site_JSBasePath)) ? ConfigItem[nameof(Site_JSBasePath)] : string.Empty;
            //        Site_Upload = ConfigItem.ContainsKey(nameof(Site_Upload)) ? ConfigItem[nameof(Site_Upload)] : string.Empty;
            //        Site_i1 = ConfigItem.ContainsKey(nameof(Site_i1)) ? ConfigItem[nameof(Site_i1)] : string.Empty;
            //        Site_Config = ConfigItem.ContainsKey(nameof(Site_Config)) ? ConfigItem[nameof(Site_Config)] : string.Empty;
            //        Service_Coupon2 = ConfigItem.ContainsKey(nameof(Service_Coupon2)) ? ConfigItem[nameof(Service_Coupon2)] : string.Empty;
            //        Service_User = ConfigItem.ContainsKey(nameof(Service_User)) ? ConfigItem[nameof(Service_User)] : string.Empty;

            //    }
            //}
            ////设置本地数据
            //if (EnvironmentType == 10 && ConfigItem.Count == 0)
            //{
            //    Service_MPAuth = ConfigurationManager.AppSettings[nameof(Service_MPAuth)];
            //    ConfigItem.Add(nameof(Service_MPAuth), Service_MPAuth);

            //    Site_Passport = ConfigurationManager.AppSettings[nameof(Site_Passport)];
            //    ConfigItem.Add(nameof(Site_Passport), Site_Passport);

            //    Site_PMSN = ConfigurationManager.AppSettings[nameof(Site_PMSN)];
            //    ConfigItem.Add(nameof(Site_PMSN), Site_PMSN);

            //    Service_OPService = ConfigurationManager.AppSettings[nameof(Service_OPService)];
            //    ConfigItem.Add(nameof(Service_OPService), Service_OPService);

            //    Site_JSBasePath = ConfigurationManager.AppSettings[nameof(Site_JSBasePath)];
            //    ConfigItem.Add(nameof(Site_JSBasePath), Site_JSBasePath);

            //    Site_Upload = ConfigurationManager.AppSettings[nameof(Site_Upload)];
            //    ConfigItem.Add(nameof(Site_Upload), Site_Upload);

            //    Site_i1 = ConfigurationManager.AppSettings[nameof(Site_i1)];
            //    ConfigItem.Add(nameof(Site_i1), Site_i1);

            //    Site_Config = ConfigurationManager.AppSettings[nameof(Site_Config)];
            //    ConfigItem.Add(nameof(Site_Config), Site_Config);

            //    Service_Coupon2 = ConfigurationManager.AppSettings[nameof(Service_Coupon2)];
            //    ConfigItem.Add(nameof(Service_Coupon2), Service_Coupon2);

            //    Service_User = ConfigurationManager.AppSettings[nameof(Service_User)];
            //    ConfigItem.Add(nameof(Service_User), Service_User);

            //}
            #endregion

            Service_MPAuth = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_MPAuth)];


            Site_Passport = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Site_Passport)];

            Site_PMSN = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Site_PMSN)];

            Service_OPService = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_OPService)];

            Site_JSBasePath = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Site_JSBasePath)];

            Site_JSBasePath2 = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Site_JSBasePath2)];


            Site_Upload = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Site_Upload)];


            Site_i1 = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Site_i1)];


            Site_Config = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Site_Config)];


            Service_Coupon2 = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Coupon2)];


            Service_User = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_User)];



            Site_Coupon = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Site_Coupon)];

            
            Site_CatCoupon = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Site_CatCoupon)];


            Site_Coupon_Whole = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Site_Coupon_Whole)];


            UploadUrl = Site_Upload + "UpLoadFiles/UpLoadFile/";

            Service_LiteApp = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_LiteApp)];



            Service_MessageCenter = Mallcoo.AspNetCore.ConfigurationManager.AppSettings[nameof(Service_MessageCenter)];
        }

        #endregion
    }
}