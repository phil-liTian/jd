
using Mc.ClientUser.Auth.CacheClient;
using Mc.Mobile.WebSite.Util;
using Mc.Mobile.WebSite.Util.Controllers;
using Mc.Mobile.WebSite.Util.Filters;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    //[Mc.Mobile.WebSite.Util.Filters.Theme]
    public class BaseController : BasicController
    {
        private static UserAuthClient userAuthClient;
        public BaseController(UserAuthClient _userAuthClient)
        {
            userAuthClient = _userAuthClient;
        }
        /// <summary>
        /// 获取uid
        /// </summary>
        /// <returns></returns>
        public static async Task<long> GetUID()
        {
            var token = "";
            if (!string.IsNullOrWhiteSpace(HttpContextData.Token))
            {
                token = HttpContextData.Token.Split(',')[0];
                var res = await userAuthClient.GetUIDByTokenAsync(token);
                return res.Data;
            }
            else
            {
                return 0;
            }
        }                   
    }
}