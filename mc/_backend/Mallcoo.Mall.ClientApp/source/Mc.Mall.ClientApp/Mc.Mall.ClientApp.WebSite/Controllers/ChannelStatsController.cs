using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Mc.Mall.ClientApp.WebSite.Controllers
{
    /// <summary>
    /// 评论
    /// </summary>
    public class ChannelStatsController : BaseController
    {
        /// <summary>
        /// 中转页
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            return View();
        }

    }
}