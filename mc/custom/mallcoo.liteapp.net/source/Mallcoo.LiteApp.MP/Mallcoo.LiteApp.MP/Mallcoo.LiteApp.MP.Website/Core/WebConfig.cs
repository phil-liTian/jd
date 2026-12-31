using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Mallcoo.LiteApp.MP.Core
{
    public class WebConfig
    {
        #region 固定配置

        /// <summary>
        /// 配置系统环境类型（测试|0，预生产|1，生产|2，本地|10）-->
        /// </summary>
        public static readonly int EnvironmentType = Convert.ToInt32(AspNetCore.ConfigurationManager.AppSettings[nameof(EnvironmentType)]);

        public static readonly string MiniAppMainPath = AspNetCore.ConfigurationManager.AppSettings[nameof(MiniAppMainPath)];

        /// <summary>
        /// 配置系统接口地址
        /// </summary>
        public static readonly string Service_Config = AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Config)];

        /// <summary>
        /// 提示信息是否显示（0显示，1不显示）
        /// </summary>
        public static readonly string IsShowTips = AspNetCore.ConfigurationManager.AppSettings[nameof(IsShowTips)];

        /// <summary>
        /// 导出查询时间
        /// </summary>
        public static readonly string Search_Minute = AspNetCore.ConfigurationManager.AppSettings["Search_Minute"].ToString();

        #endregion

        #region 配置站点
        /// <summary>
        /// 当前站点ID
        /// </summary>
        public static readonly int CurrentSiteID = 33;

        /// <summary>
        /// 当前站点地址
        /// </summary>
        public static string Site_LiteApp = string.Empty;

        /// <summary>
        /// 菜单地址
        /// </summary>
        public static string Site_Config = string.Empty;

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
        /// 图片上传
        /// </summary>
        public static string Site_Upload = string.Empty;
        public static string Site_Upload3 = string.Empty;

        /// <summary>
        /// 资源站点
        /// </summary>
        public static string Domain_ResUrl = string.Empty;

        /// <summary>
        /// 图片查看
        /// </summary>
        public static string Site_i1 = string.Empty;

        /// <summary>
        /// JS基础路径
        /// </summary>        
        public static string Site_JSBasePath = string.Empty;

        /// <summary>
        /// opService
        /// </summary>        
        public static string Service_OpenService = string.Empty;

        /// <summary>
        /// 小程序service
        /// </summary>
        public static string Service_LiteAppService = string.Empty;

        public static string Service_LiteApp2Service = string.Empty;

        /// <summary>
        /// opService
        /// </summary>        
        public static string OpAuthKey = string.Empty;

        public static string Service_Tinker = string.Empty;

        public static string Service_Mall = string.Empty;

        public static string CrossDomainHost = string.Empty;

        /// <summary>
        /// MP站点地址
        /// </summary>
        public static string SiteDomain_MP = string.Empty;

        /// <summary>
        /// c站点地址
        /// </summary>
        public static string DomainUrl = string.Empty;

        #endregion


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

        #region 初始化

        /// <summary>
        /// 初始化
        /// </summary>
        public static void Init()
        {
            Service_MPAuth = AspNetCore.ConfigurationManager.AppSettings[nameof(Service_MPAuth)];
            Site_Passport = AspNetCore.ConfigurationManager.AppSettings[nameof(Site_Passport)];


            Site_PMSN = AspNetCore.ConfigurationManager.AppSettings[nameof(Site_PMSN)];
            Domain_ResUrl = AspNetCore.ConfigurationManager.AppSettings[nameof(Domain_ResUrl)];
            Site_Upload = AspNetCore.ConfigurationManager.AppSettings[nameof(Site_Upload)];
            Site_Upload3 = AspNetCore.ConfigurationManager.AppSettings[nameof(Site_Upload3)];
            Site_i1 = AspNetCore.ConfigurationManager.AppSettings[nameof(Site_i1)];

            Site_Config = AspNetCore.ConfigurationManager.AppSettings[nameof(Site_Config)];

            Site_JSBasePath = AspNetCore.ConfigurationManager.AppSettings[nameof(Site_JSBasePath)];

            Service_OpenService = AspNetCore.ConfigurationManager.AppSettings[nameof(Service_OpenService)];

            Service_LiteAppService = AspNetCore.ConfigurationManager.AppSettings[nameof(Service_LiteAppService)];

            Service_LiteApp2Service = AspNetCore.ConfigurationManager.AppSettings[nameof(Service_LiteApp2Service)];

            CrossDomainHost = AspNetCore.ConfigurationManager.AppSettings[nameof(CrossDomainHost)];

            Service_Mall = AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Mall)];

            Site_LiteApp = AspNetCore.ConfigurationManager.AppSettings[nameof(Site_LiteApp)];

            OpAuthKey = AspNetCore.ConfigurationManager.AppSettings[nameof(OpAuthKey)];

            Service_Tinker = AspNetCore.ConfigurationManager.AppSettings[nameof(Service_Tinker)];

            SiteDomain_MP = AspNetCore.ConfigurationManager.AppSettings[nameof(SiteDomain_MP)];

            DomainUrl = AspNetCore.ConfigurationManager.AppSettings[nameof(DomainUrl)];
        }

        #endregion 
    }
}