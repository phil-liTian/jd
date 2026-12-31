using System.Web.Http;
using WebActivatorEx;
using Mc.Invite.ClientApp.API.HostWeb;
using Swashbuckle.Application;

//[assembly: PreApplicationStartMethod(typeof(SwaggerConfig), "Register")]

namespace Mc.Invite.ClientApp.API.HostWeb
{
    public class SwaggerConfig
    {
        public static void Register()
        {
            var thisAssembly = typeof(SwaggerConfig).Assembly;

            GlobalConfiguration.Configuration
                .EnableSwagger(c =>
                    {
                        c.SchemaId(x => x.FullName);
                        c.SingleApiVersion("v1", "Mc.Invite.ClientApp.API.HostWeb");
                        c.IncludeXmlComments(string.Format("{0}/bin/Mc.Invite.ClientApp.API.HostWeb.xml", System.AppDomain.CurrentDomain.BaseDirectory));
                        c.IncludeXmlComments(string.Format("{0}/bin/Mc.Invite.ClientApp.Service.ContractModel.xml", System.AppDomain.CurrentDomain.BaseDirectory));
                    })
                .EnableSwaggerUi(c =>
                    {
                        c.DocumentTitle("ÑûÐÂÓÐÀñ-API");
                    });
        }
    }
}
