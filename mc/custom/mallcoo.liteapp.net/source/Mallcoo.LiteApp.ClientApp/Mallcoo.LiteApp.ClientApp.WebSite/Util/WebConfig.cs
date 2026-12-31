using Mallcoo.LiteApp.Business;
using System.Configuration;

namespace Mallcoo.LiteApp.ClientApp.WebSite.Util
{
    public class WebConfig
    {
        public static string SystemId
        {
            get
            {
                return GlobalConfigContainerUtil.Instance().Tracing.SystemID;
            }
        }

        public static string SystemName
        {
            get
            {
                return GlobalConfigContainerUtil.Instance().Tracing.SystemName;
            }
        }

        public static string EnvironmentType
        {
            get
            {
                return GlobalConfigContainerUtil.Instance().Tracing.Environment;
            }
        }

        /// <summary>
        /// MallClient地址
        /// </summary>
        public static string Server_MallClient =  GlobalConfigContainerUtil.Instance().Server_MallClient;

        /// <summary>
        /// 用户中心Service
        /// </summary>
        public static string Server_UserClient = GlobalConfigContainerUtil.Instance().Server_UserClient;

        /// <summary>
        /// 小程序Service
        /// </summary>
        public static string Server_LiteAppClient =GlobalConfigContainerUtil.Instance().Server_LiteAppClient;

        /// <summary>
        /// Server_OPClient
        /// </summary>
        public static string Server_OPClient =GlobalConfigContainerUtil.Instance().Server_OPClient;

        /// <summary>
        /// Server_CommonClient
        /// </summary>
        public static string Server_CommonClient = GlobalConfigContainerUtil.Instance().Server_CommonClient;

        /// <summary>
        /// 开放平台服务地址
        /// </summary>
        public static string Server_OpenPlatform =GlobalConfigContainerUtil.Instance().Server_OpenPlatform;

        /// <summary>
        /// res
        /// </summary>
        public static string SiteDomain_Res = GlobalConfigContainerUtil.Instance().SiteDomain_Res;

        /// <summary>
        /// SiteDomain_HomeApi
        /// </summary>
        public static string SiteDomain_HomeApi =GlobalConfigContainerUtil.Instance().SiteDomain_HomeApi;

        /// <summary>
        /// 付费会员
        /// </summary>
        public static string Service_Member =  GlobalConfigContainerUtil.Instance().Service_Member;

        public static string SiteDomain_Home =GlobalConfigContainerUtil.Instance().SiteDomain_Home;
        /// <summary>
        /// 
        /// </summary>
        public static string Server_UserRiskControl = GlobalConfigContainerUtil.Instance().Server_UserRiskControl;

    }
}