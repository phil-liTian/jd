using Mc.Mobile.WebSite.Util;
using Mc.Mobile.WebSite.Util.Controllers;
using Mc.Mobile.WebSite.Util.Filters;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
namespace Mc.Gift.ClientApp.WebSite.Controllers
{
    [Theme]
    [ThirdPlatformAuthID]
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