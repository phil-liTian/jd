using Microsoft.Extensions.DependencyInjection;
using Raven.Rpc.HttpProtocol;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RefreshData.Core
{
    public static class ServiceClient
    {
        public static void ServiceClientInit(this IServiceCollection services)
        {
            //初始化唯一码生成
            Mc.UniqueCode.Client.UniqueCodeAPIClient.Init(new RpcHttpClient(ConfigurationManager.AppSettings["Service_UCode"]));

            #region 初始化用户中心服务
            var userServiceRpc = new RpcHttpClient(WebConfig.Service_User);
            Mc.ClientUser.Service.Client.APIClient.Init(new RpcHttpClient(WebConfig.Service_User));
            #endregion
        }
    }
}
