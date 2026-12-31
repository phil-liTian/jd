using System.Web.Mvc;

namespace Mc.Gift.MP.WebSite.Areas.Redeem
{
    public class RedeemAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "Redeem";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            context.MapRoute(
                "Redeem_default",
                "Redeem/{controller}/{action}",
                new { action = "Index" }
            );
        }
    }
}