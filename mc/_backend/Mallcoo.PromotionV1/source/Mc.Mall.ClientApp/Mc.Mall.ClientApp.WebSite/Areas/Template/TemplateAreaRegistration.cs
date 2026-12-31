using System.Web.Mvc;

namespace Mc.Mall.ClientApp.WebSite.Areas.Template
{
    public class TemplateAreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get
            {
                return "Template";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "Template_default",
                "Template/{mid}/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional },
                namespaces: new string[] { "Mc.Mall.ClientApp.WebSite.Areas.Template.Controllers" }
            );
        }
    }
}