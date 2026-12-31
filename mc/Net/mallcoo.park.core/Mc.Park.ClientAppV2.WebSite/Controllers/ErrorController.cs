using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Park.ClientApp.WebSite.Controllers
{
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

        /// <summary>
        /// 测试页
        /// </summary>
        /// <returns></returns>
        public ActionResult Test()
        {
            return View();
        }
    }
}