using Microsoft.AspNetCore.Mvc;

namespace Mc.Custom.MP.Areas.OAM.Controllers
{
    public class PermissionController : Controller
    {
        // GET: Permission
        public ActionResult NoPermission(int type = 1)
        {
            if (type == 1)
                return View();
            else
                return View("NoPermission1");
        }

        public ActionResult NoOpen()
        {
            return View();
        }
    }
}
