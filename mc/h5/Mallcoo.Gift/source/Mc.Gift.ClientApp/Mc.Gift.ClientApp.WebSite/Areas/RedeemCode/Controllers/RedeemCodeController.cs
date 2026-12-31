using Mc.Gift.ClientApp.WebSite.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Gift.ClientApp.WebSite.Areas.RedeemCode.Controllers
{
    public class RedeemCodeController : BaseController
    {
        public async Task<ActionResult> Index()
        {
            if ((await GetUID()) == 0)
            {
                return RedirectLogin();
            }
            return View();
        }

        public ActionResult Success()
        {
            return View();
        }
    }
}