using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Settlement.MP.WebSite.App_Start
{
    public class ServiceConfig
    {
        public static void Init() {
            try
            {
                MPUserIdentity.AuthService.Client.AuthAPIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_CMSAuthService));
            }
            catch (Exception e)
            {

                throw new Exception(e.Message);
            }
        }
    }
}