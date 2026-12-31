using Mc.MallCardHelper;
using OuterApi.Util;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;
using System;

namespace OuterApi.App_Start
{
    public class ServiceConfig
    {
        public static void Init()
        {
            var rpcClient_OuterAPI = new Raven.Rpc.HttpProtocol.RpcHttpClient(Config.Outer_API);
            rpcClient_OuterAPI.RegistTracing(Config.SystemID, Config.SystemName, Config.EnvironmentType);
            Util.LoggerHelper.Init(rpcClient_OuterAPI);

            //CustomService
            var rpcClient_CustomService = new Raven.Rpc.HttpProtocol.RpcHttpClient(Config.Custom_API);
            rpcClient_CustomService.RegistTracing(Config.SystemID, Config.SystemName, Config.EnvironmentType);
            Mc.Custom.Client.APIClient.Init(rpcClient_CustomService);

            //用户中心
            var rpcClient_UserCenterService = new Raven.Rpc.HttpProtocol.RpcHttpClient(Config.UserCenterService, timeout: 60000);
            rpcClient_UserCenterService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.ClientUser.Service.Client.APIClient.Init(rpcClient_UserCenterService);

            //OpService
            var rpcClient_OpService = new Raven.Rpc.HttpProtocol.RpcHttpClient(Config.OpService, timeout: 60000);
            rpcClient_OpService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.OPService.Client.APIClient.Init(rpcClient_OpService);

            //开放平台
            Util.McOpenAPI.Init(Util.Config.MC_OpenPlatform_API);

            //3rd
            var thirdMallcardClient = new Raven.Rpc.HttpProtocol.RpcHttpClient("");
            thirdMallcardClient.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            MallCardOutSideHelper.Init(thirdMallcardClient);

            var mallClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(Config.Mall_Service);
            mallClient.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.Mall.Client.APIClient.Init(mallClient);

            var couponServiceClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(Config.CardVoucherService);
            couponServiceClient.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(couponServiceClient);

            //BI
            var biServiceClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(Config.BI_OpenAPI);
            biServiceClient.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            var rpcClient_CustomService2 = new Raven.Rpc.HttpProtocol.RpcHttpClient(Config.Custom_API);
            rpcClient_CustomService2.RegistTracing(Config.SystemID, Config.SystemName, Config.EnvironmentType);
            Mc.Custom.BIAPIClient.APIClient.Init(Util.Config.BI_OpenAPI, int.Parse(Config.EnvironmentType), rpcClient_CustomService2);
            Mc.Custom.BIAPIClient.Extension.SystemTextJsonRegister(Mc.Custom.BIAPIClient.APIClient.GetInstance);

            //customv3.service
            var customv3ServiceClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(Config.CustomV3_Service);
            customv3ServiceClient.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.OuterAPI.AllClient.APIClientV3.Init(customv3ServiceClient);

            #region 初始化DataAccess数据客户端
            var biRpc = new RpcHttpClient(Util.Config.IMSSend, timeout: 25 * 1000);
            biRpc.RegistTracing(systemID: Util.Config.SystemID, systemName: Util.Config.SystemName, environment: Util.Config.EnvironmentType.ToString());
            Mc.IMS.Client.ServiceClient.Init(biRpc);
            #endregion

            var InvoicecenterClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(Config.Invoicecenter_Api);
            InvoicecenterClient.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.InvoiceCenter.Client.APIClient.Init(InvoicecenterClient);
        }
    }
}