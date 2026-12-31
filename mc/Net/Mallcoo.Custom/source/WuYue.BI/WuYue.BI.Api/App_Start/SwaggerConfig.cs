using System.Web.Http;
using WebActivatorEx;
using WuYue.BI.Api;
using Swashbuckle.Application;

[assembly: PreApplicationStartMethod(typeof(SwaggerConfig), "Register")]

namespace WuYue.BI.Api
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
                        c.SingleApiVersion("v1", "WuYue.BI.Api");
                        c.IncludeXmlComments(string.Format("{0}/bin/WuYue.BI.Api.xml", System.AppDomain.CurrentDomain.BaseDirectory));
                        c.IncludeXmlComments(string.Format("{0}/bin/WuYue.BI.ContractModel.XML", System.AppDomain.CurrentDomain.BaseDirectory));
                    })
                .EnableSwaggerUi(c =>
                    {
                    });
        }
    }
}
