using Mc.Custom.ClientApp.WebSite.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    public class TestController : Controller
    {
        [HttpGet]
        public ContentResult Invoke()
        {
           var mobile = "15100000021";
           var timestamp = DateTime.Now.ToMilliseconds();
           var redirectUrl = "https://m.mallcoo.cn/12371/a/home";
            //3、md5,校验签名
            StringBuilder sbs = new StringBuilder();
            sbs.Append($"timestamp={timestamp}&");
            sbs.Append($"mobile={mobile}&");
            sbs.Append($"redirectUrl={redirectUrl}");
            string ss = sbs.ToString().ToMd532();

            var rs = HttpUtility.UrlEncode(redirectUrl);
            var smb = mobile.DES64Encrypt("%&YY&TC%");
            var smbb = HttpUtility.UrlEncode(smb);
            var ms = HttpUtility.UrlDecode(smbb).DES64Decrypt("%&YY&TC%");

            return new ContentResult { Content = "OK", ContentEncoding = Encoding.UTF8, ContentType = "text/html" };
        }

        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult Index()
        {
            return View();
        }
        /// <summary>
        /// 测试打开微信小程序
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult WXOpenLaunchWeapp()
        {
            return View();
        }
    }
}