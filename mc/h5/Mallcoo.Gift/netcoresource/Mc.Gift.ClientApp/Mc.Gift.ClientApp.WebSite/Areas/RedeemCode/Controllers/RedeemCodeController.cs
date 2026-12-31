using Mc.ClientUser.Auth.CacheClient;
using Mc.Gift.ClientApp.WebSite.Controllers;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Gift.ClientApp.WebSite.Areas.RedeemCode.Controllers
{
    [Area("RedeemCode")]
    public class RedeemCodeController : BaseController
    {
        public RedeemCodeController(UserAuthClient _userAuthClient) : base(_userAuthClient)
        {
        }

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