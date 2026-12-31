using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Mc.Mobile.WebSite.Util.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Content.ClientApp.WebSite.Controllers
{
    // 客户经理首页
    public class CMManagerController : BaseController
    {
        
        [CheckLogin]
        public ActionResult Index()
        {
            return View();
        }
        [CheckLogin]
        public ActionResult AddMessage()
        {
            return View();
        }
    }
}