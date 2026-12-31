using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Newtonsoft.Json;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    public class YLController : BaseController
    {
        /// <summary>
        /// 扫码积分
        /// </summary>
        /// <param name="from"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> QR(string from, string token)
        {
            var uid = await GetUID();
            if (uid == 0)
            {
                return RedirectLogin();
            }
            ViewBag.UID = uid;
            return View();
            //var user = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
            //{
            //    MallID = MallID,
            //    UserID = uid
            //});
            //if (user.Code == 1)
            //{
            //    var ConfigKey = "QRScanPoint_RedirectURL";
            //    var memberid = user.Data.RefID;
            //    string url = await GetMallExConfig(MallID, ConfigKey, 5);
            //    if (string.IsNullOrEmpty(url))
            //    {
            //        return Content("商场未配置扫码积分");
            //    }
            //    url = url.Replace("{mallid}", MallID + "");
            //    url = url.Replace("{from}", from);
            //    url = url.Replace("{token}", token);
            //    url = url.Replace("{memberid}", memberid);
            //    return Redirect(url);
            //}
            //else
            //{
            //    return Content($"code:{user.Code},message:{user.Message}");
            //}
        }

        public async Task<ActionResult> Point()
        {
            var uid = await GetUID();
            if (uid == 0)
            {
                return RedirectLogin();
            }

            var user = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
            {
                MallID = MallID,
                UserID = uid
            });
            if (user.Code == 1)
            {
                var urlConfigKey = "Point_RedirectURL";
                string memberid = user.Data.RefID;
                string url = await GetMallExConfig(MallID, urlConfigKey, 5);
                var urlParamConfigKey = "Point_Redirect_Param";
                string urlParam = await GetMallExConfig(MallID, urlParamConfigKey, 5);
                if (string.IsNullOrEmpty(url) || string.IsNullOrEmpty(urlParam))
                {
                    return Content("商场未配置积分商城");
                }
                var urlParams = urlParam.Split(new string[] { "#" }, StringSplitOptions.RemoveEmptyEntries);
                if (urlParams.Length != 3)
                {
                    return Content("商场配置积分商城错误");
                }
                string appid = urlParams[0];
                string storeId = urlParams[1];
                string orgCode = urlParams[2];

                url = url.Replace("{appid}", appid);
                url = url.Replace("{storeId}", storeId);
                url = url.Replace("{orgCode}", orgCode);
                url = url.Replace("{memberid}", memberid);
                return Redirect(url);
            }
            else
            {
                return Content($"code:{user.Code},message:{user.Message}");
            }

        }

        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public async Task<ActionResult> Park()
        {
            return View();
        }

        /// <summary>
        /// 获取商场扩展配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="key">配置key</param>
        /// <param name="cacheTime">webcache缓存时间 分钟</param>
        /// <returns></returns>
        private async Task<string> GetMallExConfig(long mallID, string key, int cacheTime)
        {
            var result = "";
            string cacheKey = $"{key}_{mallID}";
            if (cacheTime != 0)
            {
                var cacheObj = HttpContext.Cache.Get(cacheKey);
                if (cacheObj != null)
                {
                    result = cacheObj as string;
                    return result;
                }
            }

            var oauthConfig = await Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest
            {
                MallID = mallID,
                ConfigKey = key
            });
            if (oauthConfig.Code == 0)
            {
                return null;
            }
            result = oauthConfig.Data.ConfigValue;
            if (cacheTime > 0)
            {
                //webCache
                HttpContext.Cache.Insert(cacheKey, result, null, DateTime.UtcNow.AddMinutes(cacheTime), System.Web.Caching.Cache.NoSlidingExpiration);
            }
            return result;
        }
    }
}