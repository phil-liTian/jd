using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Content.ClientApp.WebSite.Controllers
{
    public class CommonController : BaseController
    {
        private const string title = "暂无内容";
        private const string des = "哎呀，暂时还没有内容哦！";
        [ActionName("nothing")]
        public ActionResult NoContent(string title = title, string des = des)
        {
            ViewBag.Title = title;
            ViewBag.Des = des;
            return View("nocontent");
        }

        public ActionResult Index()
        {
            return Redirect("http://home.m-bms.cmsk1979.com/error.html");
        }
    }
}