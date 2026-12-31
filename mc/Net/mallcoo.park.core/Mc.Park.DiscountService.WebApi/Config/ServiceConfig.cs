using Mc.Park.DiscountService.WebApi.Util;
using Mc.Park.Service;
using Raven.Message.Kafka.Impl.Configuration.Simple;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;
using Raven.Serializer;

namespace Mc.Park.DiscountService.WebApi.Config
{
    public static class ServiceConfig
    {
        public static void InitClient(this IServiceCollection services)
        {
            int timeout = 3000;
            var systemID = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Tracing:SystemID"];
            var systemName = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Tracing:SystemName"];
            var environmentType = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"];

            //用户中心初始化(简略版)
            var rpcClient_user_small = new RpcHttpClient(WebConfig.UserCenterService_Standard, timeout: timeout);
            rpcClient_user_small.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            ClientUser.Service.StandardClient.APIClient.Init(rpcClient_user_small);

            var rpcClient_VipService = new RpcHttpClient(WebConfig.VipService, timeout: timeout);
            rpcClient_VipService.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            MemberPro.Service.Client.APIClient.Init(rpcClient_VipService);


            var rpcClient_ApiService = new RpcHttpClient(WebConfig.ApiSiteUrl, timeout: timeout);
            rpcClient_ApiService.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            Service.McApi.Init(rpcClient_ApiService);


            var rpcClient_CardVoucherService2 = new RpcHttpClient(WebConfig.CardVoucherService2, timeout: timeout);
            rpcClient_CardVoucherService2.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            Coupon.API.Client.V1.CouponAPIClient.Init(rpcClient_CardVoucherService2);

            //MallCardHelper
            var ThirdServiceClient = new RpcHttpClient("");
            MallCardHelper.MallCardOutSideHelper.Init(ThirdServiceClient);

            //勋章
            var rpcClient_MedalService = new RpcHttpClient(WebConfig.MedalService, timeout: timeout);
            Medal.Service.Client.ServiceClient.Init(rpcClient_MedalService);

            //BI用户标签
            var rpcClient_biService = new RpcHttpClient(WebConfig.BIService, timeout: timeout);
            rpcClient_biService.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            BIPark.Service.Client.ServiceClient.Init(rpcClient_biService);

            var rpcClient_commonService = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.CommonServiceUrl, timeout: timeout);
            rpcClient_commonService.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            Mc.Common.Service.Client.CommonServiceClient.Init(rpcClient_commonService);

            Mallcoo.XmlConfigHelper.ExtendHelper.SetXmlConfigUrl(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["InnerConfig"]);

            var clientConfig = new Raven.Message.Kafka.Impl.Configuration.Simple.ClientConfig();
            Mallcoo.AspNetCore.ConfigurationManager.AppSettings.Bind("KafkaClientConfig", clientConfig);
            clientConfig.Brokers = new List<BrokerConfig> { new BrokerConfig {
               Name=Mallcoo.AspNetCore.ConfigurationManager.AppSettings["KafkaClientConfig:Brokers:0:Name"],
               Uri=Mallcoo.AspNetCore.ConfigurationManager.AppSettings["KafkaClientConfig:Brokers:0:Uri"],
               SerializerType=SerializerType.NewtonsoftJson,
               Topics=new List<TopicConfig> { new TopicConfig
               {
                   Name=Mallcoo.AspNetCore.ConfigurationManager.AppSettings["KafkaClientConfig:Brokers:0:Topics:0:Name"],
                   SerializerType= SerializerType.NewtonsoftJson,
                   ProducerConfig=new Raven.Message.Kafka.Impl.Configuration.App.ProducerConfig {
                     acks= int.Parse(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["KafkaClientConfig:Brokers:0:Topics:0:ProducerConfig:acks"])
                   }
               } }
            } };
            Raven.Message.Kafka.Client.LoadConfig(clientConfig);

            //铜盾验证(超时时间设置1s，不能过长，否则接口受影响)
            var tdAPIBaseUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["TDAPI_BaseUrl"];
            var rpcClientTDAPIService = new RpcHttpClient(tdAPIBaseUrl, timeout: 1000);
            rpcClientTDAPIService.RegistTracing(systemID, systemName, environmentType);
            TDIdentifyClient.Init(rpcClientTDAPIService);
        }

    }
}
