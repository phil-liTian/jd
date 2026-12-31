using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Mc.Mall.MP.WebSite.Controllers
{
    /// <summary>
    /// 站住，别动！用于服务窗试验
    /// </summary>
    public class AliopenController : Controller
    {
        /// <summary>
        /// 授权回调地址
        /// </summary>
        /// <returns></returns>
        public ActionResult AuthRedirect()
        {
            return Content("success"); //返回验证通过
        }
    }
}