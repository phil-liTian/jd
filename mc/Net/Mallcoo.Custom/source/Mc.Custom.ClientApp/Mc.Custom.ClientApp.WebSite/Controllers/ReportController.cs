using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    public class ReportController : BaseController
    {

        /// <summary>
        /// 大悦城昨日报表
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        [HttpGet]
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID(isNotLoginForAli: false)]
        public async Task<ActionResult> DYCYesterdayConsume(long mid)
        {
            var openid = Mobile.WebSite.Util.SiteCommon.GetCookie(Mobile.WebSite.Util.SiteCommon.Cookie_WxAuthID);
            ViewBag.OpenID = openid;
            ViewBag.MID = mid;
#if DEBUG
            return View();
#endif
            var authConfig = await Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = mid,
                ConfigKey = "DYCYesterdayConsume_OpenIDs",
            });
            if (authConfig.Code == 1)
            {
                var openids = authConfig.Data.ConfigValue.Split(',');
                if (openids.Contains(openid))
                {
                    return View();
                }
            }
            return RedirectError();
        }
        /// <summary>
        /// 大悦城昨日报表
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        [HttpGet]
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID(isNotLoginForAli: false)]
        public async Task<ActionResult> DYCConsume(long mid)
        {
            var openid = Mobile.WebSite.Util.SiteCommon.GetCookie(Mobile.WebSite.Util.SiteCommon.Cookie_WxAuthID);
            ViewBag.OpenID = openid;
            ViewBag.MID = mid;
#if DEBUG
            return View();
#endif
            var authConfig = await Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = mid,
                ConfigKey = "DYCConsume_OpenIDs",
            });
            if (authConfig.Code == 1)
            {
                var openids = authConfig.Data.ConfigValue.Split(',');
                if (openids.Contains(openid))
                {
                    return View();
                }
            }
            return RedirectError();
            //return View();
        }

        /// <summary>
        /// 大悦城昨日报表
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        [HttpGet]
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID(isNotLoginForAli: false)]
        public async Task<ActionResult> DYCTodayConsume(long mid)
        {
            var openid = Mobile.WebSite.Util.SiteCommon.GetCookie(Mobile.WebSite.Util.SiteCommon.Cookie_WxAuthID);
            ViewBag.OpenID = openid;
            ViewBag.MID = mid;
#if DEBUG
            return View();
#endif
            var authConfig = await Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = mid,
                ConfigKey = "DYCTodayConsume_OpenIDs",
            });
            if (authConfig.Code == 1)
            {
                var openids = authConfig.Data.ConfigValue.Split(',');
                if (openids.Contains(openid))
                {
                    return View();
                }
            }
            return RedirectError();
            //return View();
        }
    }
}