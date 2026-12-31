using Mc.Mobile.WebSite.Util;
using Mc.Mobile.WebSite.Util.Controllers;
using System.Threading.Tasks;
namespace Mc.Invite.ClientApp.WebSite.Controllers
{
    [Mc.Mobile.WebSite.Util.Filters.Theme]
    public class BaseController : BasicController
    {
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
                var res = await ClientUser.Auth.CacheClient.UserAuthClient.GetUIDByTokenAsync(token);
                return res.Data;
            }
            else
            {
                return 0;
            }
        }
    }
}