using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.MemberPro.Service.HostCore.Core
{
    public static class ServiceConfig
    {
        /// <summary>
        /// 初始化接口客户端
        /// </summary>
        public static void ShardServiceClientInit(this IServiceCollection services)
        {
            #region 初始化用户中心客户端
            var userRpc = new RpcHttpClient(WebConfig.Service_User);
            userRpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.ClientUser.Service.Client.APIClient.Init(userRpc);
            #endregion

            #region 初始化支付中心客户端
            var pyCenterRpc = new RpcHttpClient(WebConfig.Service_Pay);
            pyCenterRpc.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
            Mc.PayCenter.Client.PayService.Init(pyCenterRpc);
            #endregion

            #region 初始化维保服务客户端
            var pmsService = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.PMS_Service);
            pmsService.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
            Mallcoo.PMS.Client.APIClient.Init(pmsService);
            #endregion

            #region 初始化3rd（3rd不用传baseurl）
            var mallCardHelper = new RpcHttpClient("");
            mallCardHelper.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
            Mc.MallCardHelper.MallCardOutSideHelper.Init(mallCardHelper);
            #endregion
        }
    }
}