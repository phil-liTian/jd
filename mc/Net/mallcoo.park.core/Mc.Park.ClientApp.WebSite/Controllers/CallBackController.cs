using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Park.ClientApp.WebSite.Controllers
{
    public class CallBackController : BaseController
    {
        public ActionResult WXNoSecParking()
        {
            var s = Request.Body;
            //接收从微信后台POST过来的数据
            int count = 0;
            byte[] buffer = new byte[1024];
            StringBuilder builder = new StringBuilder();
            while ((count = s.Read(buffer, 0, 1024)) > 0)
            {
                builder.Append(Encoding.UTF8.GetString(buffer, 0, count));
            }
            ViewBag.builder = builder;
            return View();
        }
    }
}