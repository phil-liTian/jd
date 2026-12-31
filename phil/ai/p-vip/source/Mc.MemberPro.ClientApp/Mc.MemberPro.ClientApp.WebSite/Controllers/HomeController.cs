using Mc.Mobile.WebSite.Util.Filters;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.MemberPro.ClientApp.WebSite.Controllers
{
    public class HomeController : BaseController
    {
        [CheckLogin(businessSourceID: "18", businessSourceData: "Home")]
        public ActionResult Index()
        {
            return View();
        }
    }
}