using Mc.Config.Service.Client;
using Mc.Promotion.BaseRepository;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Xml;

namespace Mc.Promotion.MP.WebSite.Core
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
        public static readonly int EnvironmentType = Convert.ToInt32(ConfigurationManager.AppSettings[nameof(EnvironmentType)]);

        /// <summary>
        /// 配置系统接口地址
        /// </summary>
        public static readonly string Service_Config = ConfigurationManager.AppSettings[nameof(Service_Config)];

        #endregion

        /// <summary>
        /// 当前站点地址
        /// </summary>
        public static string SiteDomain = string.Empty;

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
        /// JS基础路径
        /// </summary>        
        public static string Site_JSBasePath = string.Empty;

        /// <summary>
        /// 图片上传基础路径
        /// </summary>        
        public static string Site_Upload = string.Empty;

        /// <summary>
        /// 虚拟目录地址
        /// </summary>
        public static string Site_i1 = string.Empty;

        /// <summary>
        /// 配置中心
        /// </summary>
        public static string Site_Config = string.Empty;

        /// <summary>
        /// 标准版API
        /// </summary>
        public static string API_Home10 = string.Empty;

        /// <summary>
        /// 根图片文件夹
        /// </summary>
        public static string img_folder = ConfigurationManager.AppSettings["DynamicImgFolder"];

        /// <summary>
        /// 默认图片地址
        /// </summary>
        public static string DefaultSrc = ConfigurationManager.AppSettings["DynamicDefaultSrc"];

        /// <summary>
        /// 导出时间间隔
        /// </summary>
        public static string Search_Minute = ConfigurationManager.AppSettings["Search_Minute"];


        #region 返回首页

        /// <summary>
        /// 返回首页
        /// </summary>
        /// <returns></returns>
        public static void GotoError(int? id = 1, string msg = "")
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

            HttpContext.Current.Response.Redirect(string.Format("/home/error?msg={0}", HttpContext.Current.Server.UrlEncode(!string.IsNullOrEmpty(msg) ? msg : err)), true);
            HttpContext.Current.Response.End();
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
            Dictionary<string, string> ConfigItem = new Dictionary<string, string>();

            if (EnvironmentType != 10)
            {
                //初始化配置系统接口
                ConfigAPIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_Config));
                //配置文件存储路径
                var configPath = "D:\\SystemConfig\\hui.mp.mallcoo.cn";
                //创建文件夹
                Mc.Web.Util.FileHelper.CreateAFolder(configPath);
                //设置配置文件地址
                ConfigAPIClient.FileAddress = configPath + "\\config.json";

                //获取配置信息
                var data = ConfigAPIClient.GetInstance.GetByType(new Config.ContractModel.DTO.Config.GetByTypeParam() { type = (Config.Enum.SettingType)EnvironmentType });
                if (data.Code == Config.Code.Code.Success)
                {
                    ConfigItem = data.Data;
                    SiteDomain = ConfigItem.ContainsKey("Site_Coupon") ? ConfigItem["Site_Coupon"] : string.Empty;
                    Service_MPAuth = ConfigItem.ContainsKey(nameof(Service_MPAuth)) ? ConfigItem[nameof(Service_MPAuth)] : string.Empty;
                    Site_Passport = ConfigItem.ContainsKey(nameof(Site_Passport)) ? ConfigItem[nameof(Site_Passport)] : string.Empty;
                    Site_PMSN = ConfigItem.ContainsKey(nameof(Site_PMSN)) ? ConfigItem[nameof(Site_PMSN)] : string.Empty;
                    Site_JSBasePath = ConfigItem.ContainsKey(nameof(Site_JSBasePath)) ? ConfigItem[nameof(Site_JSBasePath)] : string.Empty;
                    Site_Upload = ConfigItem.ContainsKey(nameof(Site_Upload)) ? ConfigItem[nameof(Site_Upload)] : string.Empty;
                    Site_i1 = ConfigItem.ContainsKey(nameof(Site_i1)) ? ConfigItem[nameof(Site_i1)] : string.Empty;
                    Site_Config = ConfigItem.ContainsKey(nameof(Site_Config)) ? ConfigItem[nameof(Site_Config)] : string.Empty;
                    API_Home10 = ConfigItem.ContainsKey(nameof(API_Home10)) ? ConfigItem[nameof(API_Home10)] : string.Empty;
                }
            }
            //设置本地数据
            if (EnvironmentType == 10 && ConfigItem.Count == 0)
            {
                ConfigItem.Add("Site_Coupon", ConfigurationManager.AppSettings[nameof(SiteDomain)]);
                SiteDomain = ConfigurationManager.AppSettings[nameof(SiteDomain)];

                ConfigItem.Add(nameof(Service_MPAuth), ConfigurationManager.AppSettings[nameof(Service_MPAuth)]);
                Service_MPAuth = ConfigurationManager.AppSettings[nameof(Service_MPAuth)];

                ConfigItem.Add(nameof(Site_Passport), ConfigurationManager.AppSettings[nameof(Site_Passport)]);
                Site_Passport = ConfigurationManager.AppSettings[nameof(Site_Passport)];

                ConfigItem.Add(nameof(Site_PMSN), ConfigurationManager.AppSettings[nameof(Site_PMSN)]);
                Site_PMSN = ConfigurationManager.AppSettings[nameof(Site_PMSN)];

                ConfigItem.Add(nameof(Site_JSBasePath), ConfigurationManager.AppSettings[nameof(Site_JSBasePath)]);
                Site_JSBasePath = ConfigurationManager.AppSettings[nameof(Site_JSBasePath)];

                ConfigItem.Add(nameof(Site_Upload), ConfigurationManager.AppSettings[nameof(Site_Upload)]);
                Site_Upload = ConfigurationManager.AppSettings[nameof(Site_Upload)];

                ConfigItem.Add(nameof(Site_i1), ConfigurationManager.AppSettings[nameof(Site_i1)]);
                Site_i1 = ConfigurationManager.AppSettings[nameof(Site_i1)];

                ConfigItem.Add(nameof(Site_Config), ConfigurationManager.AppSettings[nameof(Site_Config)]);
                Site_Config = ConfigurationManager.AppSettings[nameof(Site_Config)];

                ConfigItem.Add(nameof(API_Home10), ConfigurationManager.AppSettings[nameof(API_Home10)]);
                API_Home10 = ConfigurationManager.AppSettings[nameof(API_Home10)];


                //ConfigItem.Add(nameof(DBConfigHelp.MongoDB_MP_Coupon), System.Configuration.ConfigurationManager.ConnectionStrings[nameof(DBConfigHelp.MongoDB_MP_Coupon)].ConnectionString);
                //ConfigItem.Add(nameof(DBConfigHelp.MongoDB_MP_Coupon_Ext), System.Configuration.ConfigurationManager.ConnectionStrings[nameof(DBConfigHelp.MongoDB_MP_Coupon_Ext)].ConnectionString);
                ConfigItem.Add(nameof(DBConfigHelp.MongoDB_MP_SP_Mall), System.Configuration.ConfigurationManager.ConnectionStrings[nameof(DBConfigHelp.MongoDB_MP_SP_Mall)].ConnectionString);
            }

            //初始化数据库配置信息
            DBConfigHelp.Init(ConfigItem);
        }

        #endregion
    }
}