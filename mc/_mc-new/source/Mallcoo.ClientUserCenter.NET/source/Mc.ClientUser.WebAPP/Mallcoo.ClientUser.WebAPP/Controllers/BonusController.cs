using Mc.Mobile.WebSite.Util.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.WebAPP.Controllers
{
    public class BonusController : BaseController
    {
        [CheckLogin]
        public ActionResult Pdetail()
        {
            return View();
        }
    }
}