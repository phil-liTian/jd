using Mc.MessageCenter.Client.Std;
using Mc.Promotion.BaseRepository;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.Tracing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.TaskWorkerService
{
    /// <summary>
    /// 初始化客户端
    /// </summary>
    public static class ServiceConfig
    {
        public static void InitClient(this IServiceCollection services)
        {
            WebConfig.Init();
          /*  Dictionary<string, string> ConfigItem = new Dictionary<string, string>();
            ConfigItem.Add(nameof(DBConfigHelp.MongoDB_MP_SP_Mall), AppSettings.Key("MongoDB_MP_SP_Mall:ConnectionString"));
            ConfigItem.Add(nameof(DBConfigHelp.Promotion_Redis_Host), AppSettings.Key("Promotion_Redis_Host"));
            ConfigItem.Add(nameof(DBConfigHelp.Promotion_Redis_DB), AppSettings.Key("Promotion_Redis_DB"));
            //初始化数据库配置信息
            DBConfigHelp.Init(ConfigItem);*/

            //WebConfig.Init();
            Action<HttpResponseMessage, RpcContext, TraceLogs> TraceExtensionAct = (response, context, trace) =>
            {
                IEnumerable<string> values = null;
                response.RequestMessage?.Headers?.TryGetValues("RP-time", out values);
                string nginxResTime = values?.FirstOrDefault();
                if (!string.IsNullOrWhiteSpace(nginxResTime))
                {
                    trace.Extensions.Add("NginxResTime", nginxResTime);
                }
            };
            #region 20240913 咨询产品后 去掉 消息中心1.0
            #region 消息中心客户端初始化

            /*var messageServiceClient = new RpcHttpClient(AppSettings.Key("Service_MessageCenter"), timeout: 3000);            */
            /*var messageServiceClient = new RpcHttpClient(WebConfig.Service_MessageCenter, timeout: 3000);
            TemplateMessageService.Init(messageServiceClient);*/
            #endregion
            #endregion

            #region 消息中心客户端初始化2.0
            //var templateMessageService2 = new Raven.Rpc.HttpProtocol.RpcHttpClient(AppSettings.Key("Service_MessageCenter2"));
            var templateMessageService2 = new RpcHttpClient(WebConfig.Service_MessageCenter2, timeout: 3000);
            Mc.MessageCenter2.Client.Std.MessageService.Init(templateMessageService2);
            #endregion

            #region 注册 2.0发券接口
            //var carkVoucherClient_v2 = new RpcHttpClient(AppSettings.Key("Service_Coupon_v2"));
            var carkVoucherClient_v2 = new RpcHttpClient(WebConfig.Service_Coupon_v2);
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(carkVoucherClient_v2);
            #endregion

            var mallServiceClient = new RpcHttpClient(WebConfig.Service_Mall);
            Mc.Mall.Client.APIClient.Init(mallServiceClient);


            #region 支付中心
            //猫酷卡券API
            //var rpcClient_PayService = new Raven.Rpc.HttpProtocol.RpcHttpClient(AppSettings.Key("Service_Pay"));
            var rpcClient_PayService = new RpcHttpClient(WebConfig.Service_Pay);
            Mc.PayCenter.Client.PayService.Init(rpcClient_PayService);
            #endregion

            #region 用户中心客户端初始化
            //var userServiceRPCClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(AppSettings.Key("Service_User"));
            var userServiceRPCClient = new RpcHttpClient(WebConfig.Service_User);
            Mc.ClientUser.Service.Client.APIClient.Init(userServiceRPCClient);
            #endregion

            #region 资格优惠
            //var commpageClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(AppSettings.Key("ParkDiscount_Service"));
            var commpageClient = new RpcHttpClient(WebConfig.ParkDiscount_Service);
            Mc.Discount.Service.Client.ServiceClient.Init(commpageClient);
            #endregion

            #region 用于脱敏
            var mpUserClient = new RpcHttpClient(WebConfig.MPUserService);
            Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.Init(mpUserClient);
            #endregion

            #region 优惠核心
            //var discountCoreClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(AppSettings.Key("Park_Discount"));
            var discountCoreClient = new RpcHttpClient(WebConfig.Park_Discount);
            Mc.Park.DiscountCore.Client.ServiceClient.Init(discountCoreClient);
            #endregion
            //TaskCore.Service.RabbitMQClient.Init(AppSettings.Key("RabbitMq_Connection_String"));
            TaskCore.Service.RabbitMQClient.Init(WebConfig.RabbitMq_Connection_String);
            //TaskCore.Service.MQClient.GetClient(AppSettings.Key("RabbitMq_Connection_String"), TaskCore.Service.MQClient.Name);

            Mc.PromotionMQ.Client.RabbitMQClient.Init(WebConfig.RabbitMq_Connection_String);

            Mc.ActivitySignMQ.Client.RabbitActivityMQClient.Init(WebConfig.RabbitMq_Activity_String);
            //var tuanClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(AppSettings.Key("Tuan_Sservice"));
            var tuanClient = new RpcHttpClient(WebConfig.Tuan_Sservice);
            Mc.Tuan.Service.Client.APIClient.Init(tuanClient);
        }
    }
}
