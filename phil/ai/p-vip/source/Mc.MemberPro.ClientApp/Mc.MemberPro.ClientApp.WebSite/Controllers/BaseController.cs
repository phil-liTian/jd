using Mc.MemberPro.ClientApp.WebSite.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.MemberPro.ClientApp.WebSite.Controllers
{
    /// <summary>
    /// 基础控制器
    /// </summary>
    [Mc.Mobile.WebSite.Util.Filters.Theme]
    [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]
    public class BaseController : Mc.Mobile.WebSite.Util.Controllers.BasicController
    {
        
    }
}