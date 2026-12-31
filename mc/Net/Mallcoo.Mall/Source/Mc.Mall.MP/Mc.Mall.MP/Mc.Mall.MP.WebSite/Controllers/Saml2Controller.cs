using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Mc.Mall.MP.WebSite.Util;

namespace Mc.Mall.MP.WebSite.Controllers
{
    public class Saml2Controller : Controller
    {
        /// <summary>
        ///  用于微软的3秒连登  由于微软方只会取域名，不会处理后面的路径，所以做一个强行跳转到passport站点
        /// </summary>
        /// <returns></returns>
        public ActionResult Authenticate()
        {            
            return Redirect($"{CommonBLL.Current_SiteDomain_MP}api/passport/saml2/authenticate/azure-ad");
        }
    }
}