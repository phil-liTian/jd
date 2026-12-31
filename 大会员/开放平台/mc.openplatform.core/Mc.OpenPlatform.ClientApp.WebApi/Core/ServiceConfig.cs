using Mc.OpenPlatform.ClientApp.WebApi.Core;
using Raven.Message.Kafka.Impl.Configuration.Simple;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;
using Raven.Serializer;
using System.ComponentModel;

namespace Mc.Openplatform.ClientApp.WebApi.Core
{
    public class ServiceConfig
    {
        public static void Init()
        {
            int timeout = 5 * 1000;//接口超时时间

            #region 初始化开放平台服务        
            var openRpc = new RpcHttpClient(WebConfig.Service_Open, timeout: timeout);
            openRpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.OpenPlatform.Client.Auth.Client.APIClient.Init(openRpc);
            #endregion

            #region 初始化开放平台服务V2      
            var open2Rpc = new RpcHttpClient(WebConfig.Service_Open2, timeout: 25 * 1000);
            open2Rpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.OpenPlatform.Service2.Client.APIClient.Init(open2Rpc);
            #endregion

            #region 初始化券系统接口客户端(最新版)

            var couponV2Rpc = new RpcHttpClient(WebConfig.Service_Coupon2, timeout: timeout);
            couponV2Rpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(couponV2Rpc);

            #endregion

            #region 初始化武商券接口客户端
            var couponWuShangRpc = new RpcHttpClient(WebConfig.Service_CouponWuShang, timeout: timeout);
            couponV2Rpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.Coupon.WuShang.Service.Client.ApiClient.Init(couponWuShangRpc);
            #endregion

            #region 初始化用户中心接口

            var userRpc = new RpcHttpClient(WebConfig.Service_User, timeout: timeout);
            userRpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.ClientUser.Service.Client.APIClient.Init(userRpc);

            #endregion

            #region 活动优惠接口服务

            var huiRpc = new RpcHttpClient(WebConfig.Service_Hui, timeout: timeout);
            huiRpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.Promotion.Service.Client.APIClient.Init(huiRpc);

            #endregion

            #region 初始化标准版商场基础信息服务接口

            var mallRpc = new RpcHttpClient(WebConfig.Service_Mall, timeout: timeout);
            mallRpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.Mall.Client.APIClient.Init(mallRpc);

            #endregion

            #region 初始化消息中心服务接口

            var messageCenter2Rpc = new RpcHttpClient(WebConfig.Service_MessageCenter2, timeout: timeout);
            messageCenter2Rpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.MessageCenter2.Client.Std.MessageService.Init(messageCenter2Rpc);

            #endregion

            #region 初始化车场服务接口

            var parkRpc = new RpcHttpClient(WebConfig.Service_Park);
            parkRpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.Park.Service.Open.Client.ServiceClient.Init(parkRpc);

            #endregion

            #region 初始化电影服务接口

            //var movieRpc = new RpcHttpClient(WebConfig.Service_Movie, timeout: timeout);
            //movieRpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            //Mc.Movie.Client.APIClient.Init(movieRpc);

            #endregion

            #region 初始化短信服务接口

            SmsHelper.SmsOutSideHelper.Set3rdSms(WebConfig.Service_3rdSms);

            #endregion

            #region 初始化礼品服务接口

            var giftRpc = new RpcHttpClient(WebConfig.Service_Gift, timeout: timeout);
            giftRpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.Gift.Client.APIClient.Init(giftRpc);

            #endregion

            #region 初始化大礼包服务接口

            var giftbagRpc = new RpcHttpClient(WebConfig.Service_GiftBag, timeout: timeout);
            giftbagRpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.PackageSpree.Client.APIClient.Init(giftbagRpc);

            #endregion

            #region 初始化用户对接客户端

            var userConnectRpc = new RpcHttpClient(WebConfig.Service_UserConnect, timeout: timeout);
            userConnectRpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            UserConnect.Client.UserConnectService.Init(userConnectRpc);

            #endregion

            #region 初始化消费对接客户端(与用户服务地址相同)

            var consumeConnectRpc = new RpcHttpClient(WebConfig.Service_User, timeout: timeout);//与用户服务地址相同
            consumeConnectRpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.Consume.Service.Client.APIClient.Init(consumeConnectRpc);

            #endregion

            #region 初始化满赠客户端
            var incentiveRpc = new RpcHttpClient(WebConfig.Service_Incentive, timeout: timeout);
            incentiveRpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.Incentive.Service.Client.APIClient.Init(incentiveRpc);
            #endregion

            #region 初始化拉卡拉对接接口
            var posPayeRpc = new RpcHttpClient(WebConfig.Service_Pay, timeout: timeout);
            posPayeRpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.PayCenter.Client.PayService.Init(posPayeRpc);
            #endregion

            #region  初始化微信发送消息
            var weiXinMsgRpc = new RpcHttpClient(WebConfig.Service_OPService, timeout: timeout);
            weiXinMsgRpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.OPService.Client.APIClient.Init(weiXinMsgRpc);
            #endregion

            #region  初始化团购
            var TuanRpc = new RpcHttpClient(WebConfig.Service_Tuan, timeout: timeout);
            TuanRpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.Tuan.Service.Client.APIClient.Init(TuanRpc);
            #endregion

            #region 定制站点客户端
            var customRpc = new RpcHttpClient(WebConfig.Service_Custom, timeout: timeout);
            customRpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.Custom.Client.APIClient.Init(customRpc);
            #endregion

            #region 初始化付费会员客户端
            var vipRpc = new RpcHttpClient(WebConfig.Service_VIP, timeout: timeout);
            vipRpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.MemberPro.Service.Client.APIClient.Init(vipRpc);
            #endregion

            #region 初始化BI数据客户端
            var biRpc = new RpcHttpClient(WebConfig.Service_BI, timeout: 25 * 1000);
            biRpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.DataAccess.Client.ApiClient.Init(biRpc);
            #endregion

            #region  人脸识别
            //var FaceRpc = new RpcHttpClient(WebConfig.Service_Face, timeout: timeout);
            //FaceRpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            //Mc.Face.Service.Client.APIClient.Init(FaceRpc);
            #endregion

            #region 车场BI数据推送
            var parkBIRpc = new RpcHttpClient(WebConfig.Service_ParkBI, timeout: timeout);
            parkBIRpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            WuYue.BI.Client.APIClient.Init(parkBIRpc);
            #endregion

            #region BI新的客户端
            var biv2Rpc = new RpcHttpClient(WebConfig.Service_BI_V2, timeout: 25 * 1000);
            biv2Rpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.BIOpenApi.Client.ApiClient.Init(biv2Rpc);
            #endregion


            #region 初始化后端用户接口服务
            var mpUserRpc = new RpcHttpClient(WebConfig.Service_MPAuth, timeout: timeout);
            mpUserRpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.Init(mpUserRpc);
            #endregion

            #region  内容管理
            var ContentRpc = new RpcHttpClient(WebConfig.Service_Content, timeout: timeout);
            ContentRpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.Content.Service.Client.APIClient.Init(ContentRpc);
            #endregion

            #region  IMS
            var IMSRpc = new RpcHttpClient(WebConfig.Service_IMS, timeout: timeout);
            IMSRpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            Mc.IMS.Client.ServiceClient.Init(IMSRpc);
            #endregion

            #region shopping.service
            var ShoppingRpc = new RpcHttpClient(WebConfig.Service_Shopping, timeout: timeout);
            ShoppingRpc.RegistTracing(systemID: WebConfig.SystemID, systemName: WebConfig.SystemName, environment: WebConfig.EnvironmentType.ToString());
            ShoppingMall.Service.Client.APIClient.Init(ShoppingRpc);
            #endregion

            #region kfk init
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
            #endregion
        }
    }
}
