using ConfigurationManager = Mallcoo.AspNetCore.ConfigurationManager;
namespace Mc.Gift.MP.API.HostWeb.Util
{
    public class WebConfig
    {

        /// <summary>
        /// 标准页面的域名
        /// </summary>
        public static string SiteDomain_MP = ConfigurationManager.AppSettings["SiteDomain_MP"];

        /// <summary>
        /// 上传文件
        /// </summary>
        public static string UploadBasePath =  ConfigurationManager.AppSettings["UploadBasePath"];

        /// <summary>
        /// 场景值
        /// </summary>
        public static string AIGC_ScenarioIdNo = ConfigurationManager.AppSettings["AIGC_ScenarioIdNo"];

        /// <summary>
        /// 访问地址
        /// </summary>
        public static string AIGC_ServiceUrl = ConfigurationManager.AppSettings["AIGC_ServiceUrl"];
    }
}
