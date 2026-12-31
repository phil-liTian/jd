using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Mc.Mall.ClientApp.WebSite.Controllers
{
    public class CommonController : BaseController
    {
        [HttpPost]
        public JsonResult JSSDKConfig(string url)
        {
            return Json(new { WxconfigSuccess = 0, wxConfig = GetWxConfig_Async(url) });
        }

        public new ActionResult Redirect(string url)
        {
            return base.Redirect(url);
        }
        
    }
}