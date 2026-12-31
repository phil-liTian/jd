using Raven.Rpc.HttpProtocol;
using ShoppingMall.Mobile.WebSite.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShoppingMall.Mobile.WebSite.App_Start
{
    public class ServiceConfig
    {
        public static void Init()
        {
            #region 用户中心接口
            //var userClient = new RpcHttpClient(WebConfig.SiteDomain_ClientUser_Service);
            //日志调用链 TODO
            //userClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, Mc.Mobile.WebSite.Util.BasicWebConfig.EnvironmentType);
            //初始化用户中心接口
            //Mc.ClientUser.Client.APIClient.Init(userClient);
            #endregion
        }
    }
}