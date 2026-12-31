using Mallcoo.Extensions;
using Mc.Coupon.Weixin.Task.HostWeb.Core;
using Raven.Rpc.HttpProtocol.Tracing;
using Raven.Rpc.Tracing.WebHost;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Routing;

namespace Mc.Coupon.Weixin.Task.HostWeb
{
    public class WebApiApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            HttpConfiguration config = GlobalConfiguration.Configuration;

            GlobalConfiguration.Configure(WebApiConfig.Register);
            FilterConfig.RegisterGlobalFilters(config.Filters);

            //接入Tracing
            TracingConfig.UseTracingContext(
                new Raven.Rpc.Tracing.Record.TracingRecordKafka(WebConfig.TracingLogKafkaBroker),
                WebConfig.SystemID,
                WebConfig.SystemName,
                WebConfig.EnvironmentType.ToString()
            );

            //接口客户端初始化
            ServiceClientInit();

            #region 初始化消息队列服务
            MQService.Client.RabbitMQClient.Init(WebConfig.RabbitMq_Connection);
            #endregion

            //集中式日志
            NLogFactory.Init();
        }

        /// <summary>
        /// 接口客户端初始化
        /// </summary>
        private void ServiceClientInit()
        {
            #region 清结算中心服务初始化
            var settlementService = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_Settlement);
            settlementService.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Settlement.Service.Client.APIClient.Init(settlementService);
            #endregion

            #region 微信券渠道初始化
            var wxCouponService = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_CouponWX, timeout: 3600000);
            wxCouponService.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.Coupon.Weixin.WebApi.Client.V1.WxCouponAPIClient.Init(wxCouponService);
            #endregion
        }
    }
}
