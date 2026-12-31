using Mc.ClientUser.Auth.CacheClient;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Mall.ClientApp.WebSite.Controllers
{
    public class OtherController : BaseController
    {
        /// <summary>
        /// 敬请期待
        /// </summary>
        /// <returns></returns>
        public ActionResult ComingSoon()
        {
            return View();
        }

    }
}