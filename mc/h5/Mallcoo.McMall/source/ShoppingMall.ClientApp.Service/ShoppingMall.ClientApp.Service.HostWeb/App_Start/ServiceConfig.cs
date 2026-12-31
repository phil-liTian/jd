using Raven.Rpc.HttpProtocol;
using ShoppingMall.ClientApp.Service.HostWeb.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShoppingMall.ClientApp.Service.HostWeb
{
    public class ServiceConfig
    {
        public static void Init()
        {
            #region 公共服务
            var commonRpcClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(System.Configuration.ConfigurationManager.AppSettings["Service_Common"]);
            Mc.Common.Service.Client.CommonServiceClient.Init(commonRpcClient);
            #endregion

            #region 用户中心服务
            //初始化用户中心服务
            var rpcClient_UserCenterService = new RpcHttpClient(WebConfig.Service_User);
            //添加tracing 调用日志链
            //rpcClient_UserCenterService.RegistTracing(Web.Util.WebConfig.SystemID, Util.WebConfig.SystemName, Util.WebConfig.EnvironmentType.ToString());
            //Mc.ClientUser.Client.APIClient.Init(rpcClient_UserCenterService);
            //初始化用户Service服务
            Mc.ClientUser.Service.Client.APIClient.Init(rpcClient_UserCenterService);
            #endregion

            #region 唯一码服务
            var rpcClient_UniqueCode = new RpcHttpClient(WebConfig.SiteDomain_UniqueCodeService);
            Mc.UniqueCode.Client.UniqueCodeAPIClient.Init(rpcClient_UniqueCode);
            #endregion

            #region 支付中心
            var rpcClient_PayCenter = new RpcHttpClient(WebConfig.Service_PayCenter);
            Mc.PayCenter.Client.PayService.Init(rpcClient_PayCenter);
            #endregion

            #region MallService
            var rpcClient_MallService = new RpcHttpClient(WebConfig.Service_Mall);
            Mc.Mall.Client.APIClient.Init(rpcClient_MallService);
            #endregion

            #region 付费会员
            var rpcClient_VIP = new RpcHttpClient(WebConfig.Service_VIP);
            Mc.MemberPro.Service.Client.APIClient.Init(rpcClient_VIP);
            #endregion

            #region 卡券
            var rpcClient_Coupon = new RpcHttpClient(WebConfig.Service_Coupon);
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(rpcClient_Coupon);
            #endregion

            #region 优惠核心
            Mc.Park.DiscountService.Client.ServiceClient.Init(new RpcHttpClient(WebConfig.PromotionServiceUrl));
            #endregion

            #region Shopping.service

            ShoppingMall.Service.Client.APIClient.Init(new RpcHttpClient(WebConfig.ShoppingService));

            #endregion

            #region 3rd
            Mc.MallCardHelper.MallCardOutSideHelper.Init(new RpcHttpClient(""));
            #endregion

        }
    }
}