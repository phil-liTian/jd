using Mc.ClientUser.Auth.CacheClient;
using Mc.Content.Entity;
using Mc.Mobile.WebSite.Util;
using Mc.Mobile.WebSite.Util.Controllers;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
namespace Mc.Content.ClientApp.WebSite.Controllers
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
                var clientUser = RepositoryContainer.Resolve<UserAuthClient>();
                var res = await clientUser.GetUIDByTokenAsync(token);
                return res.Data;
            }
            else
            {
                return 0;
            }
        }                   
    }
}