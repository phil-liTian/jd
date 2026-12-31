using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    public class TestController : Controller
    {
        //
        // GET: /Test/
        public ActionResult Index()
        {
            var ss=System.Web.HttpContext.Current.User.Identity.Name;
            var s1= Mc.MPUserIdentity.AuthService.Client.HttpContextData.Token;
            ViewBag.CurrentName1 = ss;
            ViewBag.CurrentName2 = s1;
            return View();
        }

        /// <summary>
        /// 点火
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public string Invoke()
        {
            return "OK";
        }
    }
}