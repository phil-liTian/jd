using Mc.CardVoucher.ClientApp.Business.RpcClient.MpAuth;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;

namespace Mc.CardVoucher.ClientApp.WebSite
{
    public static class GlobalService
    {
        #region 初始化接口客户端
        /// <summary>
        /// 初始化接口客户端
        /// </summary>
        public static void Init()
        {
            #region 初始化OPService的接口服务
            var opRpc = new RpcHttpClient(WebConfig.Service_OPService);
            opRpc.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
            Mc.OPService.Client.APIClient.Init(opRpc);
            #endregion

            #region 初始化用户中心服务
            var userServiceRpc = new RpcHttpClient(WebConfig.Service_User);
            userServiceRpc.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
            Mc.ClientUser.Service.Client.APIClient.Init(userServiceRpc);
            #endregion

            //#region 初始化卡卷接口服务
            //var cvServiceRpc = new RpcHttpClient(WebConfig.Service_Coupon);
            //cvServiceRpc.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
            //Mc.CardVoucher.Service.Client.APIClient.Init(cvServiceRpc);
            //#endregion

            #region 初始化卡卷V2接口服务
            var cvServiceRpc2 = new RpcHttpClient(WebConfig.Service_Coupon2);
            cvServiceRpc2.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(cvServiceRpc2);
            #endregion

            #region 初始化电子印章接口服务
            RpcHttpClient echossServiceRpc = new RpcHttpClient(WebConfig.Service_Echoss);
            echossServiceRpc.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
            Mc.Echoss.Service.Client.APIClient.Init(echossServiceRpc);
            #endregion

            #region 初始化猫管家接口服务
            RpcHttpClient catCouponServiceRpc = new RpcHttpClient(WebConfig.Service_CatCoupon);
            catCouponServiceRpc.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
            Mc.CatCoupon.API.Client.CatCouponAPIClient.Init(catCouponServiceRpc);
            #endregion

            #region 初始化MallService接口服务
            RpcHttpClient mallServiceRpc = new RpcHttpClient(WebConfig.Service_Mall);
            mallServiceRpc.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
            Mc.Mall.Client.APIClient.Init(mallServiceRpc);
            #endregion


            #region 初始化MpAuth接口服务
            RpcHttpClient mpAuthServiceRpc = new RpcHttpClient(WebConfig.Service_MpAuth);
            mallServiceRpc.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
            MpAuthServiceClient.Init(mpAuthServiceRpc);
            #endregion
        }
        #endregion
    }

}