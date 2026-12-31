using Mc.Incentive.ClientApp.WebSite;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;

namespace Mc.Incentive.ClientApp.WebApp
{
    public static class GlobalService
    {
        public static IServiceCollection InitGlobalService(this IServiceCollection services)
        {
            // 在应用程序启动时运行的代码

            #region 初始化用户中心服务
            var userServiceRpc = new RpcHttpClient(WebConfig.Service_User);
            userServiceRpc.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
            Mc.ClientUser.Service.Client.APIClient.Init(userServiceRpc);
            #endregion

            #region 初始化满赠Service
            var incentiveRPCClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_Incentive, timeout: 20000);
            incentiveRPCClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
            Mc.Incentive.Service.Client.APIClient.Init(incentiveRPCClient);
            #endregion

            #region 初始化服务市场
            var appStoreRPCClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_AppStore);
            appStoreRPCClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
            Mc.AppStore.Client.APIClient.Init(appStoreRPCClient);
            #endregion

            return services;
        }
    }

    //#region 消息队列本地错误日志处理

    ///// <summary>
    ///// 消息队列本地错误日志处理
    ///// </summary>
    //public class LocalLoger : Raven.MessageQueue.ILoger
    //{
    //    /// <summary>
    //    /// 记录错误日志
    //    /// </summary>
    //    /// <param name="ex"></param>
    //    /// <param name="dataObj"></param>
    //    public void LogError(Exception ex, object dataObj)
    //    {
    //        Mc.Log.Log4Helper.GetInstance.Error_Sys(dataObj.ToString(), ex);
    //    }
    //}

    //#endregion
}
