using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Park.ClientApp.WebSite.Areas.ParkV3.Controllers
{
    [Area("ParkV3")]
    public class ErrorController : BaseController
    {
        /// <summary>
        /// 错误页
        /// </summary>
        /// <returns></returns>
        [Mobile.WebSite.Util.Filters.GlobalConfig(ignoreMallID: true)]
        public ActionResult Error()
        {
            return View();
        }

    }
}