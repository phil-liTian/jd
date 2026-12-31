using Mc.Mobile.WebSite.Util;

namespace Mc.ClientUser.WebAPP.Util
{
    public class DictData
    {
        /// <summary>
        /// 个人中心配置URL的替换
        /// </summary>
        public readonly static Dictionary<string, string> UserSettingUrlDict = new Dictionary<string, string>()
        {
            { "{{SiteDomain_Home}}",BasicWebConfig.SiteDomain_Home},
            { "{{SiteDomain_UserCenter}}",BasicWebConfig.SiteDomain_UserCenter},
            { "{{SiteDomain_Park}}",BasicWebConfig.SiteDomain_Park},
            { "{{SiteDomain_Tuan}}",BasicWebConfig.SiteDomain_Tuan},
            { "{{SiteDomain_Movie}}",BasicWebConfig.SiteDomain_Movie}
        };
    }
}