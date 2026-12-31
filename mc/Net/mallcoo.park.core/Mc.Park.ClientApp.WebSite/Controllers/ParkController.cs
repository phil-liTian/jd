using Mc.Park.ClientApp.WebSite.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Park.ClientApp.WebSite.Controllers
{
    public class ParkController : BaseController
    {
        /// <summary>
        /// 视频寻车页
        /// </summary>
        /// <returns></returns>
        public ActionResult FindCar()
        {
            return View();
        }
    }
}