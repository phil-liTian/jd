using Mc.Mall.Service.HostCore.Config;
using Swashbuckle.Application;
using System;
using System.Linq;
using System.Net.Http;
using System.Web.Http;
using WebActivatorEx;
[assembly: PreApplicationStartMethod(typeof(SwaggerConfig), "Register")]
namespace Mc.Mall.Service.HostCore.Config
{
    public class SwaggerConfig
    {
        public static void Register()
        {
            var thisAssembly = typeof(SwaggerConfig).Assembly;

            GlobalConfiguration.Configuration
                .EnableSwagger(c =>
                {
                    c.SingleApiVersion("v1", "MallService");

                    c.IncludeXmlComments(GetXmlCommentsPath());
                    c.IncludeXmlComments(GetContractXmlCommentsPath());
                    c.ResolveConflictingActions(apiDescriptions => apiDescriptions.First());
                    c.RootUrl(req=> ResolveBasePath(req));
                })
                .EnableSwaggerUi(
                c=> {
                    c.EnableDiscoveryUrlSelector();
                });
        }

        private static string GetXmlCommentsPath()
        {
            return string.Format("{0}/Res/Mc.Mall.Service.HostCore.xml", System.AppDomain.CurrentDomain.BaseDirectory);
        }
        private static string GetContractXmlCommentsPath()
        {
            return string.Format("{0}/Res/Mc.Mall.Service.ContractModel.xml", System.AppDomain.CurrentDomain.BaseDirectory);
        }

        private static string ResolveBasePath(HttpRequestMessage message)
        {
            var virtualPathRoot = message.GetRequestContext().VirtualPathRoot;
            var schemeAndHost = "http://" + message.RequestUri.Host;
            if (!message.RequestUri.Host.Contains(".com") && !message.RequestUri.Host.Contains(".cn"))
                schemeAndHost += ":" + message.RequestUri.Port;
            return new Uri(new Uri(schemeAndHost, UriKind.Absolute), virtualPathRoot).AbsoluteUri;
        }
    }
}
