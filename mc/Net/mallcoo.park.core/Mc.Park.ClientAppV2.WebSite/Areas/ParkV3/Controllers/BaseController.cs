using Mc.Mobile.WebSite.Util;
using Mc.Mobile.WebSite.Util.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Mc.ClientUser.Auth.CacheClient;

namespace Mc.Park.ClientApp.WebSite.Areas.ParkV3.Controllers
{
    [Mc.Mobile.WebSite.Util.Filters.Theme]
    [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID(10)]
    public class BaseController : BasicController
    {
        public static string ChenWanTokenCookie = "ChenWanToken_1";

        private static char[] split = new[] { ',' };

        /// <summary>
        /// 获取uid
        /// </summary>
        /// <returns></returns>
        public async Task<long> GetUID()
        {
            var token = Request.Query[SiteCommon.Cookie_TokenName].FirstOrDefault();
            //var token = Request.QueryString[SiteCommon.Cookie_TokenName];
            if (string.IsNullOrWhiteSpace(token))
            {
                token = SiteCommon.GetCookie(SiteCommon.Cookie_TokenName);
            }
            if (!string.IsNullOrWhiteSpace(token))
            {
                UserAuthClient _userAuthClient = Request.HttpContext.RequestServices.GetService<UserAuthClient>();
                token = HttpUtility.UrlDecode(token);
                var _temp = token.Split(split, StringSplitOptions.RemoveEmptyEntries);

                var res = await _userAuthClient.GetUIDByTokenAsync(_temp[0]);
                if (res.Data > 0)
                {
                    return res.Data;
                }
            }
            return 0;
        }
    }
}