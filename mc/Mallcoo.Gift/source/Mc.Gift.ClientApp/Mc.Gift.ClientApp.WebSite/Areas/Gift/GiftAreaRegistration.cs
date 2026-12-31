using System.Web.Mvc;

namespace Mc.Gift.ClientApp.WebSite.Areas.Gift
{
    public class GiftAreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get
            {
                return "Gift";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "Gift_default",
                "{mid}/{action}/{id}",
                new { action = "list", id = UrlParameter.Optional, controller = "gift" },
                constraints: new { mid = @"^\d*$" }
            );
        }
    }
}