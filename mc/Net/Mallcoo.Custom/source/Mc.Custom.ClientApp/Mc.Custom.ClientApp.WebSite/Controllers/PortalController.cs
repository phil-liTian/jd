using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig;
using Mc.Mobile.WebSite.Util;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Caching;
using System.Web.Mvc;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    public class PortalController : BaseController
    {
        public async Task<ActionResult> Index(string url = "https://www.baidu.com", bool showIP = false, string openID = null, bool isInside = false)
        {
            var configStr = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new MallExtentionConfigRequest { MallID = MallID, ConfigKey = "PortalConfig" });
            var configObj = Newtonsoft.Json.JsonConvert.DeserializeObject(configStr.Data.ConfigValue) as JObject;
            var internalIP = configObj.Value<string>("IIP").Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries);
            var externalIPs = configObj.Value<string>("IP").Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries);
            if (string.IsNullOrWhiteSpace(openID))
            {
                openID = GetCookie("_wx_authid");
            }
            //如果OPENID不存在，去获取
            if (Request.IsFromWeiXin() && string.IsNullOrWhiteSpace(openID))
            {
                return Redirect(WebConfig.SiteDomain_UserCenter_WebSite + "/" + MallID + "/?redirectUrl=" + HttpUtility.UrlEncode(WebConfig.SiteDomain_WebSite + Request.Url.PathAndQuery.Remove(0, 1)));
            }

            //获取ip并判断ip是否是商场的外网IP
            var ip = GetIP();
            if (IsInMallNetWork(internalIP, externalIPs, ip) || isInside)
            {
                var cache = HttpRuntime.Cache;

                if (!string.IsNullOrWhiteSpace(openID))
                {
                    if (cache.Get(openID) == null)
                    {
                        var message = configObj.Value<string>("Connected");
                        var result = OPService.Client.APIClient.GetInstance.SendCustomMessage(new OPService.ContractModel.SendCustomMessageRequest { MallID = MallID, OpenID = openID, Content = message });
                        if (result.Code == OPService.Code.CodeEnum.Success)
                            cache.Add(openID, 1, null, Cache.NoAbsoluteExpiration, TimeSpan.FromHours(2), CacheItemPriority.Default, null);
                    }
                }
                return Redirect(url + (url.Contains("?") ? "&" : "?") + "openid=" + openID);
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(openID))
                {
                    var message = string.Format(configObj.Value<string>("NotConnect"), configObj.Value<string>("WIFI"));
                    OPService.Client.APIClient.GetInstance.SendCustomMessage(new OPService.ContractModel.SendCustomMessageRequest { MallID = MallID, OpenID = openID, Content = message });
                }
                switch (MallID)
                {
                    case 10185: return View("guide1");
                    case 10168: return View("guide1");
                }
                if (showIP)
                    ViewBag.IP = ip;
                return View("guide1");
            }
        }

        public ActionResult OpenID(string url, string idDesc="openid")
        {
            var openID = GetCookie("_wx_authid");
            //如果OPENID不存在，去获取
            if (Request.IsFromWeiXin() && string.IsNullOrWhiteSpace(openID))
            {
                return Redirect(WebConfig.SiteDomain_UserCenter_WebSite + "/" + MallID + "/?redirectUrl=" + HttpUtility.UrlEncode(WebConfig.SiteDomain_WebSite + Request.Url.PathAndQuery));
            }
            if (string.IsNullOrWhiteSpace(url))
            {
                return Content(openID);
            }
            else
            {
                return Redirect(url + (url.Contains("?") ? "&" : "?") + idDesc + "=" + openID);
            }
        }

        public async Task<ActionResult> SendCustomMessage(string openID, string message)
        {
            //var configStr = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new MallExtentionConfigRequest { MallID = MallID, ConfigKey = "PortalConfig" });
            //var configObj = Newtonsoft.Json.JsonConvert.DeserializeObject(configStr.Data.ConfigValue) as JObject;
            //if (string.IsNullOrWhiteSpace(message))
            //{
            //    message = string.Format(configObj.Value<string>("NotConnect"), configObj.Value<string>("WIFI"));
            //}
            var response = await Task.Factory.StartNew(() =>OPService.Client.APIClient.GetInstance.SendCustomMessage(new OPService.ContractModel.SendCustomMessageRequest { MallID = MallID, OpenID = openID, Content = message })).ConfigureAwait(false);
            if (response.Code != OPService.Code.CodeEnum.Success)
            {
                return Json(new { m = 0, e = response.Message }, JsonRequestBehavior.AllowGet);
            }

            return Json(new { m = 1 }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// 是否在商场网络里
        /// </summary>
        /// <param name="IIP"></param>
        /// <param name="IP"></param>
        /// <param name="ip"></param>
        /// <returns></returns>
        private bool IsInMallNetWork(string[] IIP, string[] IP, string ip)
        {
            return (IIP.Length > 0 && IIP.Contains(getIPPrefix(ip, 2))) || (IP.Length > 0 && IP.Contains(ip));
        }

        /// <summary>
        /// 获取IP地址前几位
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="count">前几位</param>
        /// <returns></returns>
        public static string getIPPrefix(string ip, int first)
        {
            var startCount = 0;
            var index = 1;
            var result = string.Empty;
            while (startCount < first)
            {
                index = ip.IndexOf(".");
                result += ip.Substring(0, index + 1);
                ip = ip.Substring(index + 1);
                startCount++;
            }
            return result.Substring(0, result.Length - 1);
        }

        private static string GetIP()
        {
            try
            {
                string ip = System.Web.HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
                if (string.IsNullOrEmpty(ip) || ip == "unknown") { ip = System.Web.HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"]; }
                if (string.IsNullOrEmpty(ip) || ip == "unknown") { ip = System.Web.HttpContext.Current.Request.UserHostAddress; }
                if (ip.Contains(",")) { ip = ip.Split(',')[0]; }

                return ip;
            }
            catch (Exception)
            {
                return "";
            }
        }

        private static string GetCookie(string cookieName)
        {
            if (System.Web.HttpContext.Current.Request.Cookies[cookieName] == null)
            {
                return string.Empty;
            }
            var val = System.Web.HttpContext.Current.Request.Cookies[cookieName].Value;
            if (val == null || val.Trim() == string.Empty) { return string.Empty; }
            return HttpUtility.UrlDecode(val, System.Text.Encoding.GetEncoding("GB2312"));
        }
    }
}