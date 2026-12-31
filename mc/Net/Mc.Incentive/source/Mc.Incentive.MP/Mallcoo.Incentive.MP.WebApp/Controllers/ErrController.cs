using Microsoft.AspNetCore.Mvc;

namespace Mc.Incentive.MP.WebSite.Controllers
{
    public class ErrController : BaseController
    {
        // GET: Err
        public ActionResult Index(string msg)
        {            
            ViewBag.user = Identity.CMSUser;
            ViewBag.MSG = msg;
            return View();
        }
    }
}