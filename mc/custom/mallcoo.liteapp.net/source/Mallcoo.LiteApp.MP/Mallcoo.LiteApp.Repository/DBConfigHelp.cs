using Mallcoo.LiteApp.Business;

namespace Mallcoo.LiteApp.Repository
{
    /// <summary>
    /// 数据库的一些配置信息
    /// </summary>
    public class DBConfigHelp
    {
        /// <summary>
        /// 标准版库(读SP_Mall)
        /// </summary>
        public static string MongoDB_MP_SP_Mall = string.Empty;

        /// <summary>
        /// 礼品卡库
        /// </summary>
        public static string MongoDB_MP_LiteApp = string.Empty;

        /// <summary>
        /// 开放平台大数据数据库名称
        /// </summary>
        public static string MongoDB_MP_OPService = string.Empty;

        /// <summary>
        /// 初始化
        /// </summary>
        public static void Init()
        {
            MongoDB_MP_SP_Mall = GlobalConfigContainerUtil.Instance().MongoDB_MP_SP_Mall?.ConnString;

            MongoDB_MP_LiteApp = GlobalConfigContainerUtil.Instance().MongoDB_MP_LiteApp.ConnString;

            MongoDB_MP_OPService = GlobalConfigContainerUtil.Instance().MongoDB_MP_OPService.ConnString;
        }
    }
}
