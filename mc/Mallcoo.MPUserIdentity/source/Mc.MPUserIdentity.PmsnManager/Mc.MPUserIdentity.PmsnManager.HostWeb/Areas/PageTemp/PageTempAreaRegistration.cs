using System.Web.Mvc;

namespace Mc.MPUserIdentity.PmsnManager.HostWeb.Areas.PageTemp
{
    public class PageTempAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "PageTemp";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            context.MapRoute(
                "PageTemp_default",
                "PageTemp/{folder}/{name}.html",
                new { controller = "Home", action = "Template", id = UrlParameter.Optional },
                new[] { "Mc.MPUserIdentity.PmsnManager.HostWeb.Areas.PageTemp.Controllers" }
            );

            context.MapRoute(
                "PageTemp",
                "PageTemp/{folder}/{name}",
                new { controller = "Home", action = "Temp", id = UrlParameter.Optional },
                new[] { "Mc.MPUserIdentity.PmsnManager.HostWeb.Areas.PageTemp.Controllers" }
            );
        }
    }
}