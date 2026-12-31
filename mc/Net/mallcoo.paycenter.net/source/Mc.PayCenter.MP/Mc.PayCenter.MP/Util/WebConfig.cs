using Mc.PayCenter.Config;
using System.Xml;

namespace Mc.PayCenter.MP.Util
{
    public class WebConfig
    {
        /// <summary>
        /// 当前站点ID
        /// </summary>
        public static readonly int CurrentSiteID = 16;

        /// <summary>
        /// 当前站点
        /// </summary>
        public static string SiteDomain = ConfigContainer.Instance.Get("SiteDomain");

        /// <summary>
        /// 登录地址
        /// </summary>
        public static string Site_Passport = ConfigContainer.Instance.Get("Site_Passport");

        /// <summary>
        /// 用户身份服务
        /// </summary>
        public static string Service_MPAuth = ConfigContainer.Instance.Get("Service_MPAuth");

        /// <summary>
        /// 登录站点地址
        /// </summary>
        public static string SiteDomain_Login = ConfigContainer.Instance.Get("Site_Passport");

        /// <summary>
        /// 菜单地址
        /// </summary>
        public static string SiteDomain_MPAuth = ConfigContainer.Instance.Get("Site_PMSN");

        /// <summary>
        /// 导出时间间隔
        /// </summary>
        public static string Search_Minute = ConfigContainer.Instance.Get("Search_Minute");

        /// <summary>
        /// 虚拟目录地址
        /// </summary>
        public static string Site_i1 = ConfigContainer.Instance.Get("Site_i1");

        /// <summary>
        /// 图片上传基础路径
        /// </summary> 
        public static string Site_Upload = ConfigContainer.Instance.Get("Site_Upload");
        /// <summary>
        /// C端地址
        /// </summary>
        public static string Site_CClient = ConfigContainer.Instance.Get("Site_CClient");


        /// <summary>
        /// 猫管家站点
        /// </summary>
        public static string Site_M2Domain = ConfigContainer.Instance.Get("Site_M2Domain");


        /// <summary>
        /// 资源站点地址
        /// </summary>
        public static string SiteDomain_Res = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_Res"];

        /// <summary>
        /// PMSN后台
        /// </summary>
        public static string SiteDomain_PMSN = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_PMSN"];
        /// <summary>
        /// MP站点地址
        /// </summary>
        public static string SiteDomain_MP = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_MP"];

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