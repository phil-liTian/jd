using Mc.MPUserIdentity.AuthService.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace Mc.Custom.MP.WebSite
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            RouteConfig.RegisterRoutes(RouteTable.Routes);

            ServiceConfig.Init();
            AuthAPIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_CMSAuthService));

            Mc.OPService.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_OpService));

            Mallcoo.BzLog.RMQ.RabbitMQClient.Init("RabbitMQ_BzLog", new BzLog());
            // WeiXin.McOpenApi.Init(WebConfig.OpenAPI);
            Business.BIBusiness.Init(WebConfig.IsPublished);

        }
    }

    public class BzLog : Mallcoo.BzLog.Interfaces.ILogger
    {
        public void LogError(string errorMessage, Exception ex, object dataObj)
        {
            try
            {
                new Task(async () =>
                {
                    await Mc.Custom.Client.APIClient.GetInstance.AddExceptionLog(new ClientApp.Service.ContractModel.Logs.ExceptionLogRequest()
                    {
                        Type = 0,
                        TypeName = "BZLog日志",
                        Exception = $"{errorMessage}:{ex?.Message ?? ""}"
                    });
                }).Start();
            }
            catch (Exception)
            {
                throw;
            }
           
        }
    }
}