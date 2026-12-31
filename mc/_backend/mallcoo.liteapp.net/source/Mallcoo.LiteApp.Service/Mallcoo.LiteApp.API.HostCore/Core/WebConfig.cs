using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Repository;
using Mc.Config.Service.Client;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;

namespace Mallcoo.LiteApp.API.HostCore.Core
{
    /// <summary>
    /// 配置信息管理
    /// </summary>
    public class WebConfig
    {
        #region 固定配置

        /// <summary>
        /// 系统ID
        /// </summary>
        public static readonly string SystemID = "LiteApp_Service";

        /// <summary>
        /// 系统名称
        /// </summary>
        public static readonly string SystemName = "小程序接口服务";

        /// <summary>
        /// 配置系统环境类型（测试|0，预生产|1，生产|2，本地|10）-->
        /// </summary>
        private static int? environmentType;

        /// <summary>
        /// 配置系统环境类型（测试|0，预生产|1，生产|2，本地|10）-->
        /// </summary>
        public static int EnvironmentType
        {
            get
            {
                if (!environmentType.HasValue)
                {
                    environmentType = Convert.ToInt32(GlobalConfigContainerUtil.Instance().Tracing.Environment);
                }
                return environmentType.Value;
            }
        }


        /// <summary>
        /// 配置系统接口地址
        /// </summary>
        public static readonly string Service_Config = GlobalConfigContainerUtil.Instance().Service_Config;

        /// <summary>
        /// 订单总金额的限额
        /// </summary>
        public static readonly string OrderPriceLimit = GlobalConfigContainerUtil.Instance().OrderPriceLimit;

        public static readonly string Service_OpenService = GlobalConfigContainerUtil.Instance().Service_OpenService;

        public static readonly string Service_LiteApp2Service = GlobalConfigContainerUtil.Instance().Service_LiteApp2Service;

        public static readonly string MiniAppMainPath = GlobalConfigContainerUtil.Instance().MiniAppMainPath;

        public static readonly string UploadBasePath = GlobalConfigContainerUtil.Instance().UploadBasePath;
        #endregion


        #region 初始化配置信息

        /// <summary>
        /// 初始化配置信息
        /// </summary>
        public static void Init()
        {
            //初始化数据库配置信息
            DBConfigHelp.Init();
        }

        #endregion
    }
}
