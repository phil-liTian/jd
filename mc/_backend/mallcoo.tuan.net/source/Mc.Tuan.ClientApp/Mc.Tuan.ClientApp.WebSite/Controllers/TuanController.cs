using Microsoft.AspNetCore.Mvc;
using System.Web;

namespace Mc.Tuan.ClientApp.WebSite.Controllers
{
    public class TuanController : BaseController
    {
        // GET: Groupon
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Detail()
        {
            return View();
        }

        /// <summary>
        /// 快照
        /// </summary>
        /// <returns></returns>
        public ActionResult Snap()
        {
            return View();
        }

        [HttpGet]
        public string SetCookie(string key, string value)
        {
            if (!string.IsNullOrEmpty(key) || !string.IsNullOrEmpty(value))
            {
                SetSiteCookie(key, value);
            }
            return string.Empty;
        }

        /// <summary>
        /// 写入cookie
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="domain"></param>
        /// <param name="expires">设置过期时间：以秒为单位</param>
        private void SetSiteCookie(string key, string value, string domain = null, double expires = 0)
        {
            var cookie = Request.Cookies[key];
            //如果domain为null，则默认取值BasicWebConfig.CookieCommonDomain

            CookieOptions option = new CookieOptions();


            if (domain == null)
            {
                domain = "m-t.mallcoo.cn";
            }
            if (domain != null)
            {
                option.Domain = domain;
            }
            //如果过期时间为0，则取默认值30天。
            if (expires == 0)
            {
                expires = 30 * 24 * 60 * 60;
            }
            option.Expires = DateTime.Now.AddSeconds(expires); //DateTime.Now.AddDays(BasicWebConfig.CookieExpiresDays);
            Response.Cookies.Append(key, HttpUtility.UrlEncode(value), option);
        }

    }
}