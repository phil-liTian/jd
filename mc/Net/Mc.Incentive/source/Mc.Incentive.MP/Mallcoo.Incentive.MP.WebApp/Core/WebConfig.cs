using System.Xml;
using Microsoft.AspNetCore.Mvc;
using ConfigurationManager = System.Configuration.ConfigurationManager;
using HttpContext = System.Web.HttpContext;

namespace Mc.Incentive.MP.WebSite.Core
{
    public class WebConfig
    {
        #region 固定配置

        /// <summary>
        /// 配置系统环境类型（测试|0，预生产|1，生产|2，本地|10）-->
        /// </summary>
        public static readonly int EnvironmentType = Convert.ToInt32(ConfigurationManager.AppSettings[nameof(EnvironmentType)]);

        #endregion

        /// <summary>
        /// 当前站点地址
        /// </summary>
        public static string SiteDomain = ConfigurationManager.AppSettings[nameof(SiteDomain)];

        /// <summary>
        /// 重复导出时间限制
        /// </summary>
        public static string Search_Minute = ConfigurationManager.AppSettings[nameof(Search_Minute)];

        /// <summary>
        /// 插件ID
        /// </summary>
        public static string PluginNo = ConfigurationManager.AppSettings[nameof(PluginNo)];

        /// <summary>
        /// CMS用户身份服务
        /// </summary>
        public static string Service_MPAuth = ConfigurationManager.AppSettings[nameof(Service_MPAuth)];
        public static string CMSAuthService = ConfigurationManager.AppSettings[nameof(CMSAuthService)];

        /// <summary>
        /// 单点登录地址
        /// </summary>
        public static string Site_Passport = ConfigurationManager.AppSettings[nameof(Site_Passport)];

        /// <summary>
        /// 授权中心
        /// </summary>
        public static string Site_PMSN = ConfigurationManager.AppSettings[nameof(Site_PMSN)];

        /// <summary>
        /// JS基础路径
        /// </summary>        
        public static string Site_JSBasePath = ConfigurationManager.AppSettings[nameof(Site_JSBasePath)];

        /// <summary>
        /// JS基础路径2（仅域名，不包含后续url）
        /// </summary>        
        public static string Site_JSBasePath2 = ConfigurationManager.AppSettings[nameof(Site_JSBasePath2)];

        /// <summary>
        /// 图片上传基础路径
        /// </summary>        
        public static string Site_Upload = ConfigurationManager.AppSettings[nameof(Site_Upload)];

        /// <summary>
        /// 虚拟目录地址
        /// </summary>
        public static string Site_i1 = ConfigurationManager.AppSettings[nameof(Site_i1)];

        /// <summary>
        /// 配置中心
        /// </summary>
        public static string Site_Config = ConfigurationManager.AppSettings[nameof(Site_Config)];

        /// <summary>
        /// 用户数据
        /// </summary>
        public static string Service_User = ConfigurationManager.AppSettings[nameof(Service_User)];

        /// <summary>
        /// 卡券后台(选择券)
        /// </summary>
        public static string Site_Coupon = ConfigurationManager.AppSettings[nameof(Site_Coupon)];

        /// <summary>
        /// 抽奖后台(选择抽奖)
        /// </summary>
        public static string Site_MP_Lottery = ConfigurationManager.AppSettings[nameof(Site_MP_Lottery)];

        /// <summary>
        /// V2抽奖后台(选择抽奖)
        /// </summary>
        public static string Site_MP_Lottery_V2 = ConfigurationManager.AppSettings[nameof(Site_MP_Lottery_V2)];

        /// <summary>
        /// 抽奖后台(接口)V2
        /// </summary>
        public static string Service_LotteryV2 = ConfigurationManager.AppSettings[nameof(Service_LotteryV2)];

        /// <summary>
        /// 卡券2(接口)
        /// </summary>
        public static string Service_Coupon2 = ConfigurationManager.AppSettings[nameof(Service_Coupon2)];

        /// <summary>
        /// 满赠(接口)
        /// </summary>
        public static string Service_Incentive = ConfigurationManager.AppSettings[nameof(Service_Incentive)];

        /// <summary>
        /// 下载中心
        /// </summary>
        public static string Site_MP = ConfigurationManager.AppSettings[nameof(Site_MP)];

        /// <summary>
        /// 服务市场接口
        /// </summary>
        public static string Service_AppStore = ConfigurationManager.AppSettings[nameof(Service_AppStore)];

        /// <summary>
        /// res资源
        /// </summary>
        public static string SiteDomain_Res = ConfigurationManager.AppSettings[nameof(SiteDomain_Res)];

        /// <summary>
        /// res资源
        /// </summary>
        public static string SiteDomain_MpRes = ConfigurationManager.AppSettings[nameof(SiteDomain_MpRes)];

        /// <summary>
        /// 插件
        /// </summary>
        public static string Site_Plugin = ConfigurationManager.AppSettings[nameof(Site_Plugin)];


        /// <summary>
        /// 销控
        /// </summary>
        public static string PMS_Service = ConfigurationManager.AppSettings[nameof(PMS_Service)];

        /// <summary>
        /// 满赠C端详情页url
        /// </summary>
        public static string Site_Client_Incentive_DetailUrl = ConfigurationManager.AppSettings[nameof(Site_Client_Incentive_DetailUrl)];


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
            return new RedirectResult(string.Format("/err/Index?msg={0}", !string.IsNullOrEmpty(msg) ? msg : err));
        }

        #endregion

        #region 返回统一没有权限页面

        /// <summary>
        /// 返回统一没有权限页面
        /// </summary>
        /// <returns></returns>
        public static void GoNoPermission(long mallID)
        {
            HttpContext.Current.Response.Redirect(string.Format("{0}Incentive/Synopsis?mallID={1}&groupID=1", SiteDomain, mallID));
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

    }
}