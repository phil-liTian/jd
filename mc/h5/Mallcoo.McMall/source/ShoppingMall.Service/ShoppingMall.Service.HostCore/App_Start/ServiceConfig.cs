using Raven.Rpc.HttpProtocol;
using ShoppingMall.Service.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShoppingMall.Service.HostCore.App_Start
{
    public class ServiceConfig
    {
        public static void Init()
        {
            //初始化配置信息
            WebConfig.Init();

            #region 用户中心服务
            //初始化用户中心服务
            var rpcClient_UserCenterService = new RpcHttpClient(WebConfig.Service_User, timeout: 30000);
            Mc.ClientUser.Service.Client.APIClient.Init(rpcClient_UserCenterService);
            #endregion

            #region 唯一码服务
            var rpcClient_UniqueCode = new RpcHttpClient(WebConfig.SiteDomain_UniqueCodeService);
            Mc.UniqueCode.Client.UniqueCodeAPIClient.Init(rpcClient_UniqueCode);
            #endregion

            #region 支付中心
            var rpcClient_PayCenter = new RpcHttpClient(WebConfig.Service_PayCenter, timeout: 10000);
            Mc.PayCenter.Client.PayService.Init(rpcClient_PayCenter);
            #endregion

            #region 卡券
            var rpcClient_Coupon = new RpcHttpClient(WebConfig.Service_Coupon);
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(rpcClient_Coupon);
            #endregion

            #region MallService
            var rpcClient_MallService = new RpcHttpClient(WebConfig.Service_Mall);

            Mc.Mall.Client.APIClient.Init(rpcClient_MallService);
            #endregion

            #region 小程序接口服务
            var rpcClient_LiteApp = new RpcHttpClient(WebConfig.LiteApp_Service);
            Mallcoo.LiteApp.API.Client.LiteAppServiceClient.Init(rpcClient_LiteApp);
            #endregion


            #region 3rd
            Mc.MallCardHelper.MallCardOutSideHelper.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(""));
            #endregion
        }
    }
}