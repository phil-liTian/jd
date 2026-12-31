using System.Web.Http;
using WebActivatorEx;
using Mc.Custom.ClientApp.API.HostCore;
using Swashbuckle.Application;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Collections.Generic;

[assembly: PreApplicationStartMethod(typeof(SwaggerConfig), "Register")]

namespace Mc.Custom.ClientApp.API.HostCore
{
    public class SwaggerConfig
    {
        public static void Register(HttpConfiguration config)
        {
            config.EnableSwagger(c =>
                {
                    c.SchemaId(x => x.FullName);
                    c.SingleApiVersion("v1", "定制站点接口列表");
                    c.IncludeXmlComments(GetXmlCommentsPath());
                    c.IncludeXmlComments(string.Format("{0}/Mc.Custom.ClientApp.Service.ContractModel.XML", System.AppDomain.CurrentDomain.BaseDirectory));
                    c.IncludeXmlComments(string.Format("{0}/Mc.Custom.Code.XML", System.AppDomain.CurrentDomain.BaseDirectory));
                    c.ResolveConflictingActions(apiDescriptions => apiDescriptions.First());
                    c.Schemes(new List<string>() { "http", "https" });
                    c.RootUrl(e => "http://m-t.mallcoo.cn/api/custom");
                })
                .EnableSwaggerUi(c =>
                {
                    
                });
        }

        private static string GetXmlCommentsPath()
        {
            return string.Format("{0}/Mc.Custom.ClientApp.API.HostCore.XML", System.AppDomain.CurrentDomain.BaseDirectory);
        }

    }
}
