using Mc.MallCardHelper;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace Mc.InvoiceCenter.MP.WebSite
{
    public class ServiceConfig
    {
        public static void Init()
        {
            // 项目基础信息服务
            var rpcClient_MallService = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["MallService"]);
            Mc.Mall.Client.APIClient.Init(rpcClient_MallService);

            // 三方接口平台
            var thirdMallcardClient = new Raven.Rpc.HttpProtocol.RpcHttpClient("");
            MallCardOutSideHelper.Init(thirdMallcardClient);

            var PmsClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["PMS_Service"]);
            Mallcoo.PMS.Client.APIClient.Init(PmsClient);

            Mc.Custom.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.CustomService));
        }
    }
}