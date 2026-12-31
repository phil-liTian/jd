using System.Web.Mvc;

namespace ShoppingMall.Mobile.WebSite.Areas.Lsj
{
    public class LsjAreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get
            {
                return "Lsj";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "Lsj_default",
                "{mid}/Lsj/{controller}/{action}/{id}",
                new { mid = 1, controller = "Home", action = "IndexForShop", id = UrlParameter.Optional },
                new string[] { "ShoppingMall.Mobile.WebSite.Areas.Lsj.Controllers" }
            );
        }
    }
}