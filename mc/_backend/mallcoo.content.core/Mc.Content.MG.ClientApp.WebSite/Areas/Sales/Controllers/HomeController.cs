using Mc.Content.MG.ClientApp.WebSite.Controllers;
using Mc.Content.MG.ClientApp.WebSite.Filters;
using Mc.Content.MG.ClientApp.WebSite.Util;
using Mc.MPUserIdentity.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Content.MG.ClientApp.WebSite.Areas.Sales.Controllers
{
    [Area("Sales")]
    public class HomeController : BaseController
    {
        public ActionResult Index()
        {
            var hasPermission = CheckLoginUtil.IsHasPermission(Util.PermissionList.MGSalesDataMain);
            if (hasPermission)
            {
                var _platform = "";
                try
                {
                    _platform = !string.IsNullOrEmpty(Request.Query["_platform"]) ? Request.Query["_platform"] : "";
                }
                catch
                {

                }
                CMSUserType identityType;
                var userInfo = CheckLoginUtil.GetLoginUser();
                if (Identity != null)
                {
                    identityType = Identity.CMSUser.IdentityType;
                    if (identityType == CMSUserType.MallUser)
                    {
                        if (string.IsNullOrEmpty(_platform))
                            return Redirect("/a/sale/Sales/salesMall/index");
                        else
                            return Redirect($"/a/sale/Sales/salesMall/index?_platform={_platform}");
                    }
                    else if (identityType == CMSUserType.ShopUser)
                    {
                        if (string.IsNullOrEmpty(_platform))
                            return Redirect("/a/sale/Sales/salesShop/ShopStatistics");
                        else
                            return Redirect($"/a/sale/Sales/salesShop/ShopStatistics?_platform={_platform}");
                    }
                    else
                    {
                        return Content("没有当前用户访问的页面！");
                    }
                }
                return Redirect(WebConfig.SiteDomain_Login);
            }
            return Content("对不起，该页面您无权限访问！");
        }
    }
}