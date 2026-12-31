using Mallcoo.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Incentive.Task.Service.HostWeb.Core
{
    /// <summary>
    /// 初始化
    /// </summary>
    public static class InitRegister
    {
        public static void Init()
        {
            //用户中心
            var userServiceRPCClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.User_Service);
            Mc.ClientUser.Service.Client.APIClient.Init(userServiceRPCClient);

            //满赠service
            var incentiveRPCClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Incentive_Service);
            Mc.Incentive.Service.Client.APIClient.Init(incentiveRPCClient);

            //授权登陆初始化
            MPUserIdentity.AuthService.Client.AuthAPIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_MPAuth));

            //消息中心2.0初始化
            var msg2RpcClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_MessageCenter2);
            MessageCenter2.Client.Std.MessageService.Init(msg2RpcClient);

            //日志
            //NLogFactory.Init();
        }
    }
}