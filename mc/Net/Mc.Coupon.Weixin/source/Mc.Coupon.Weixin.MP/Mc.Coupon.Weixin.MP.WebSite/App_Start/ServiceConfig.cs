using Mc.Coupon.Weixin.MP.WebSite.Util;
using Mc.MPUserIdentity.AuthService.Client;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Coupon.Weixin.MP.WebSite
{
    public class ServiceConfig
    {
        public static void Init()
        {
            //授权登陆初始化
            AuthAPIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_CMSAuthService));

            //微信用户中心初始化
            var oPServiceClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_OpService, timeout: 90000);//微信图文上传较花时间
            //oPServiceClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            oPServiceClient.OnRequest += (x, y) => { };
            oPServiceClient.OnResponse += (x, y) => { };
            oPServiceClient.OnError += (x, y, u) => { };
            Mc.OPService.Client.APIClient.Init(oPServiceClient);

            #region 微信券渠道接口初始化
            var wxCouponService = new RpcHttpClient(WebConfig.Service_CouponWX, timeout: 3600000);
            //wxCouponService.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.Coupon.Weixin.WebApi.Client.V1.WxCouponAPIClient.Init(wxCouponService);
            #endregion

            #region 初始化清结算中心接口
            var settlementRpc = new RpcHttpClient(WebConfig.Service_Settlement, timeout: 30000);
            //settlementRpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.Settlement.Service.Client.APIClient.Init(settlementRpc);
            #endregion

            #region 初始化券码导出接口
            var couponcodeExportRpc = new RpcHttpClient(WebConfig.Service_CouponCodeExport);
            Mc.CouponCodeExport.Client.ApiClient.Init(couponcodeExportRpc);
            #endregion

        }
    }
}