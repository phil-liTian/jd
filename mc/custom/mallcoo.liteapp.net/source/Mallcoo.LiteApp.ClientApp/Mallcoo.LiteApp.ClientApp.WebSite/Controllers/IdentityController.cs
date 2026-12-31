using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.ClientApp.WebSite.Controllers
{
    public class IdentityController : BaseController
    {
        // GET: Identity
        public ActionResult Index()
        {
            return View();
        }


        /// <summary>
        /// 获取微信openid 【用user站点，理由：自动获取openid】
        /// </summary>
        /// <param name="callbackUrl"></param>
        /// <returns></returns>
        public ActionResult AcceptWeiXinOpenID(string callbackUrl)
        {
            ViewBag.CallbackUrl = callbackUrl;
            return View();
        }
    }
}