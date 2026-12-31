using Mc.Park.ClientApp.WebSite.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Park.ClientApp.WebSite.Controllers
{
    //[TracingLog]
    public class InvoiceController : BaseController
    {
        /// <summary>
        /// 申领页面
        /// </summary>
        /// <returns></returns>
        public ActionResult Apply()
        {
            return View();
        }

        /// <summary>
        /// 记录页面
        /// </summary>
        /// <returns></returns>
        public ActionResult List()
        {
            return View();
        }

        /// <summary>
        /// 详情页面
        /// </summary>
        /// <returns></returns>
        public ActionResult Details()
        {
            return View();
        }
    }
}