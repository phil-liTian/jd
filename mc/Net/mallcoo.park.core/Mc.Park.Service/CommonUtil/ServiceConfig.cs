using Mc.MessageCenter.Client.Std;
using Mc.MessageCenter2.Client.Std;
using Microsoft.Extensions.Configuration;
using Raven.Rpc.HttpProtocol.Tracing;
using Raven.Serializer;
using System.Collections.Generic;
using Raven.Message.Kafka.Impl.Configuration.Simple;
using Mallcoo.LiteApp.API.Client.Std;
using Raven.Rpc.HttpProtocol;

namespace Mc.Park.Service
{
    public class ServiceConfig
    {
        public static void Init()
        {
            var systemID= Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Tracing:SystemID"];
            var systemName= Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Tracing:SystemName"];
            var environmentType= Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"];
            //ApiService
            string apiServiceUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["ApiSiteUrl"];
            var rpcClient_ApiService = new Raven.Rpc.HttpProtocol.RpcHttpClient(apiServiceUrl, timeout: 5000);
            McApi.Init(rpcClient_ApiService);

            string commonServiceUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["CommonServiceUrl"];
            var rpcClient_CommonService = new Raven.Rpc.HttpProtocol.RpcHttpClient(commonServiceUrl, timeout: 5000);
            rpcClient_CommonService.RegistTracing(systemID, systemName, environmentType);
            Common.Service.Client.CommonServiceClient.Init(rpcClient_CommonService);



            string cardVoucherService2Url = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["CardVoucherService2"];
            var rpcClient_CardVoucherService2 = new Raven.Rpc.HttpProtocol.RpcHttpClient(cardVoucherService2Url, timeout: 3000);
            rpcClient_CardVoucherService2.RegistTracing(systemID, systemName, environmentType);
            Coupon.API.Client.V1.CouponAPIClient.Init(rpcClient_CardVoucherService2);

            string uniqueCodeServiceUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["UniqueCodeServiceUrl"];
            var rpcClient_UniqueCodeService = new Raven.Rpc.HttpProtocol.RpcHttpClient(uniqueCodeServiceUrl, timeout: 4000);
            //rpcClient_UniqueCodeService.RegistTracing(systemID, systemName, environmentType); 不支持连
            UniqueCode.Client.UniqueCodeAPIClient.Init(rpcClient_UniqueCodeService);

            //支付中心
            string payCenterUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["PayCenterUrl"];
            var rpcClient_PayCenterService = new Raven.Rpc.HttpProtocol.RpcHttpClient(payCenterUrl, timeout: 4000);

            rpcClient_PayCenterService.RegistTracing(systemID, systemName, environmentType);
            PayCenter.Client.PayService.Init(rpcClient_PayCenterService);

            //消息推送
            string msgCenterUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["MsgCenterUrl"];
            var rpcClient_MsgCenterService = new Raven.Rpc.HttpProtocol.RpcHttpClient(msgCenterUrl, timeout: 3000);
            rpcClient_MsgCenterService.RegistTracing(systemID, systemName, environmentType);
            TemplateMessageService.Init(rpcClient_MsgCenterService);

            //MallCardHelper
            var ThirdServiceClient = new Raven.Rpc.HttpProtocol.RpcHttpClient("");
            MallCardHelper.MallCardOutSideHelper.Init(ThirdServiceClient);

            //用户中心初始化(简略版)
            string UserUrl_small = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Service_User_Standard"];
            var rpcClient_user_small = new Raven.Rpc.HttpProtocol.RpcHttpClient(UserUrl_small, timeout: 3000);
            rpcClient_user_small.RegistTracing(systemID, systemName, environmentType);
            ClientUser.Service.StandardClient.APIClient.Init(rpcClient_user_small);

            //发票中心
            string InvoiceUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["InvoiceCenterService"];
            var InvoiceServiceClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(InvoiceUrl, timeout: 4000);
            InvoiceCenter.Client.APIClient.Init(InvoiceServiceClient);

            //优惠核心
            string parkDiscountServiceUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["ParkDiscountServiceUrl"];
            var rpcClient_DiscountService = new Raven.Rpc.HttpProtocol.RpcHttpClient(parkDiscountServiceUrl, timeout: 5000);
            rpcClient_DiscountService.RegistTracing(systemID, systemName, environmentType);
            DiscountService.Client.ServiceClient.Init(rpcClient_DiscountService);

            // OPService
            string OPServiceUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["OPService"];
            if (!string.IsNullOrWhiteSpace(OPServiceUrl))
            {
                var OPServiceUrlClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(OPServiceUrl, timeout: 4000);
                OPServiceUrlClient.RegistTracing(systemID, systemName, environmentType);
                OPService.Client.APIClient.Init(OPServiceUrlClient);
            }

            // 消息中心版本2
            string Msg2ServiceUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["Msg2ServiceUrl"];
            if (!string.IsNullOrWhiteSpace(Msg2ServiceUrl))
            {
                var Msg2ServiceUrlClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(Msg2ServiceUrl, timeout: 4000);
                Msg2ServiceUrlClient.RegistTracing(systemID, systemName, environmentType);
                MessageService.Init(Msg2ServiceUrlClient);
            }

            // MallServcie
            string mallServiceUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["MallServiceUrl"];
            if (!string.IsNullOrWhiteSpace(mallServiceUrl))
            {
                var rpcClient_MallService = new Raven.Rpc.HttpProtocol.RpcHttpClient(mallServiceUrl, timeout: 3000);
                rpcClient_MallService.RegistTracing(systemID, systemName, environmentType);
                Mc.Mall.Client.APIClient.Init(rpcClient_MallService);
            }

            // MallServiceTwo
            string mallServiceTwoUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["MallServiceTwoUrl"];
            if (!string.IsNullOrWhiteSpace(mallServiceTwoUrl))
            {
                var rpcClient_MallServiceTwo = new Raven.Rpc.HttpProtocol.RpcHttpClient(mallServiceTwoUrl, timeout: 3000);
                rpcClient_MallServiceTwo.RegistTracing(systemID, systemName, environmentType);
                Mc.MallServiceTwo.Service.Client.ServiceClient.Init(rpcClient_MallServiceTwo);
            }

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

            //小程序相关
            string rpcLiteClient_Url = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["LiteappUrl:EndPoint"];
            if (!string.IsNullOrWhiteSpace(rpcLiteClient_Url))
            {
                var rpcLiteClient_Service = new Raven.Rpc.HttpProtocol.RpcHttpClient(rpcLiteClient_Url, timeout: 5000);
                LiteAppServiceClient.Init(rpcLiteClient_Service);
            }

            //铜盾验证(超时时间设置1s，不能过长，否则接口受影响)
            var tdAPIBaseUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["TDAPI_BaseUrl"];
            if (!string.IsNullOrWhiteSpace(tdAPIBaseUrl))
            {
                var rpcClientTDAPIService = new RpcHttpClient(tdAPIBaseUrl, timeout: 1000);
                rpcClientTDAPIService.RegistTracing(systemID, systemName, environmentType);
                TDIdentifyClient.Init(rpcClientTDAPIService);
            }
        }
    }
}
