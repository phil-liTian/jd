using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Coupon.Weixin.WebService.Core
{
    public class ServiceCoreConfig
    {
        private static int timeout = 5 * 1000;//接口超时时间
        #region 初始化 接口客户端
        /// <summary>
        /// 初始化 接口客户端
        /// </summary>
        public static void InitShardServiceClient()
        {

            #region 初始化用户中心接口

            var userRpc = new RpcHttpClient(WebConfig.Service_User, timeout: timeout);
            userRpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.ClientUser.Service.Client.APIClient.Init(userRpc);

            #endregion

            #region 初始化开放平台

            var openRpc = new RpcHttpClient(WebConfig.Service_OpenPlatform, timeout: timeout);
            openRpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.OpenPlatform.Service.Client.APIClient.Init(openRpc);

            #endregion


            #region 初始化券中心接口
            var couponCenterRpc = new RpcHttpClient(WebConfig.Service_CouponCenter, timeout: timeout);
            couponCenterRpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(couponCenterRpc);
            #endregion

            #region 初始化清结算中心接口
            var settlementRpc = new RpcHttpClient(WebConfig.Service_Settlement, timeout: timeout);
            settlementRpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.Settlement.Service.Client.APIClient.Init(settlementRpc);
            #endregion

            #region 初始化消息队列服务
            WebApi.MQService.Client.RabbitMQClient.Init(WebConfig.RabbitMq_Connection_String);
            #endregion
        }
        #endregion
    }
}