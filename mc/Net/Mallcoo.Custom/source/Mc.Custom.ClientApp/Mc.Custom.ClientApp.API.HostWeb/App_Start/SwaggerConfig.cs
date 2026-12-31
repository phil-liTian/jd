using System.Web.Http;
using WebActivatorEx;
using Mc.Custom.ClientApp.API.HostWeb;
using Swashbuckle.Application;

//[assembly: PreApplicationStartMethod(typeof(SwaggerConfig), "Register")]

namespace Mc.Custom.ClientApp.API.HostWeb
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
                        c.SingleApiVersion("v1", "Mc.Custom.ClientApp.API.HostWeb");
                        c.IncludeXmlComments(string.Format("{0}/bin/Mc.Custom.ClientApp.API.HostWeb.xml", System.AppDomain.CurrentDomain.BaseDirectory));
                        c.IncludeXmlComments(string.Format("{0}/bin/Mc.Custom.ClientApp.Service.ContractModel.xml", System.AppDomain.CurrentDomain.BaseDirectory));
                    })
                .EnableSwaggerUi(c =>
                    {
                        c.DocumentTitle("¶¨ÖÆÕ¾µã-API");
                    });
        }
    }
}
