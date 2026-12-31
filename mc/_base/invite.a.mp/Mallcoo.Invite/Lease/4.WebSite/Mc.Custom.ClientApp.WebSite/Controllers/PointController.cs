using Mc.ClientUser.Auth.CacheClient;
using Mc.Custom.ClientApp.WebSite.Util;
using Mc.Mobile.WebSite.Util.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    public class PointController : BaseController
    {
        public PointController(UserAuthClient _userAuthClient) : base(_userAuthClient)
        {
        }

        [AutoGetOpenId(isHardValidOpenIdForAlipay: false,needToken:true)]
        public ActionResult Index()
        {
            return View();
        }


        [AutoGetOpenId(isHardValidOpenIdForAlipay: false, needToken: true)]
        public ActionResult Integral()
        {
            return View();
        }
    }
}
