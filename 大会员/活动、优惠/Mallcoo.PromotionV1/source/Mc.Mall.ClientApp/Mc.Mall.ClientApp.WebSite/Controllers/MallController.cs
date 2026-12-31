using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Mc.Mall.ClientApp.WebSite.Controllers
{
    /// <summary>
    /// 商场
    /// </summary>
    public class MallController : BaseController
    {
        /// <summary>
        /// 商场简介
        /// </summary>
        /// <returns></returns>
        public ActionResult Introduction()
        {
            return View();
        }

        /// <summary>
        /// 关于
        /// </summary>
        /// <returns></returns>
        public ActionResult About()
        {
            return View();
        }

        /// <summary>
        /// 商场列表（切换商场）
        /// </summary>
        /// <returns></returns>
        public ActionResult List()
        {
            return View();
        }

        /// <summary>
        /// APP 下载
        /// </summary>
        /// <returns></returns>
        public ActionResult AppDown()
        {
            return View();
        }
    }
}