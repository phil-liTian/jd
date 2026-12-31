using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace Mc.InvoiceCenter.ClientApp.WebSite.Controllers
{
    public class TestController : Controller
    {
        [HttpGet]
        public ContentResult Invoke()
        {
            return new ContentResult { Content = "OK", ContentEncoding = Encoding.UTF8, ContentType = "text/html" };
        }
    }
}