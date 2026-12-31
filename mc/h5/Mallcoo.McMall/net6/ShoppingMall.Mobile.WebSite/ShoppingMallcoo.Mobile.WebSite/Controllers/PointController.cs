using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShoppingMall.Mobile.WebSite.Controllers
{
    public class PointController : BaseController
    {
        public ActionResult List()
        {
            return View();
        }
    }
}