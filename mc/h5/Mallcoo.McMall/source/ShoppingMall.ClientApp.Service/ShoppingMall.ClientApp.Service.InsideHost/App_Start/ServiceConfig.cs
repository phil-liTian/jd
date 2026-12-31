using Raven.Rpc.HttpProtocol;
using ShoppingMall.ClientApp.Service.InsideHost.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShoppingMall.ClientApp.Service.InsideHost.App_Start
{
    public class ServiceConfig
    {
        public static void Init()
        {
            //初始化配置信息
            WebConfig.Init();

            #region 公共服务
            var commonRpcClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(System.Configuration.ConfigurationManager.AppSettings["Service_Common"]);
            Mc.Common.Service.Client.CommonServiceClient.Init(commonRpcClient);
            #endregion

            #region 用户中心服务
            //初始化用户中心服务
            var rpcClient_UserCenterService = new RpcHttpClient(WebConfig.Service_User, timeout: 30000);
            Mc.ClientUser.Client.APIClient.Init(rpcClient_UserCenterService);
            #endregion

            #region 唯一码服务
            var rpcClient_UniqueCode = new RpcHttpClient(WebConfig.SiteDomain_UniqueCodeService, timeout: 30000);
            Mc.UniqueCode.Client.UniqueCodeAPIClient.Init(rpcClient_UniqueCode);
            #endregion
        }
    }
}