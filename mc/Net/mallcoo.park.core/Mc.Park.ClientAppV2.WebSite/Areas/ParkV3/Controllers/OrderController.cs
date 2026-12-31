using Mc.Park.ClientApp.WebSite.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Park.ClientApp.WebSite.Areas.ParkV3.Controllers
{
    //[TracingLog]
    [Area("ParkV3")]
    public class OrderController : BaseController
    {
        /// <summary>
        /// 缴费列表
        /// </summary>
        /// <returns></returns>
        public ActionResult List()
        {
            return View();
        }

        /// <summary>
        /// 订单详情
        /// </summary>
        /// <returns></returns>
        public ActionResult Details()
        {
            return View();
        }

        /// <summary>
        /// 订单结果
        /// </summary>
        /// <returns></returns>
        public ActionResult PayResult()
        {
            return View();
        }
    }
}