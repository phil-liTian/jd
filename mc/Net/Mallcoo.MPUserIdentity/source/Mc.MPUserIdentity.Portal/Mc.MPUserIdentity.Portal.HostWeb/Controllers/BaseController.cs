
using Mc.MPUserIdentity.Portal.HostWeb.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Mc.MPUserIdentity.Portal.HostWeb.Controllers
{
    public class BaseController : Controller
    {
        protected override void OnException(ExceptionContext filterContext)
        {

            if (CommonBLL.EnvironmentType == "2")
            {
                CommonBLL.Goto500Error();
            }
            base.OnException(filterContext);
        }
    }
}