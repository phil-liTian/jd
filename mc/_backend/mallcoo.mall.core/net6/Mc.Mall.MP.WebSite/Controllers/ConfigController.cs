using Mc.Mall.MP.WebSite.Filters;
using Mc.Mall.MP.WebSite.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Mall.MP.WebSite.Controllers
{
    public class ConfigController : BaseController
    {
        /// <summary>
        /// 配置中心
        /// </summary>
        /// <returns></returns>
        
        public async Task<ActionResult> ConfigCenter()
        {
            ViewBag.mallID = Identity.MallID;
            return View();
        }
    }
}