
using Mallcoo.LiteApp.API.Client;
using Mc.MallCardHelper;
using Mc.OA.ClientApp.Service.ContractModel.NewProduct;
using Raven.Rpc.HttpProtocol.Tracing;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;

namespace Mc.Custom.ClientApp.API.HostCore.Config
{
    public class ServiceConfig
    {
        public static void Init()
        {
            //UserCenterService
            Service.CommonService.Init(Util.Config.EnvironmentType);

            string userServiceUrl = ConfigurationManager.AppSettings["UserCenterService"];
            var rpcClient_UserCenterService = new Raven.Rpc.HttpProtocol.RpcHttpClient(userServiceUrl, timeout: 5000);
            rpcClient_UserCenterService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.ClientUser.Service.Client.APIClient.Init(rpcClient_UserCenterService);

            var rpcClient_ConsumService = new Raven.Rpc.HttpProtocol.RpcHttpClient(userServiceUrl, timeout: 5000);
            rpcClient_ConsumService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.Consume.Service.Client.APIClient.Init(rpcClient_ConsumService);

            string faceServiceUrl = ConfigurationManager.AppSettings["UserCenterFaceService"];
            Face.Service.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(faceServiceUrl, timeout: 5000));


            var thirdMallcardClient = new Raven.Rpc.HttpProtocol.RpcHttpClient("");
            thirdMallcardClient.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            MallCardOutSideHelper.Init(thirdMallcardClient);


            string cardServiceUrl = ConfigurationManager.AppSettings["CardVoucherService"];
            var rpcClient_CardVoucherService = new Raven.Rpc.HttpProtocol.RpcHttpClient(cardServiceUrl, timeout: 5000);
            rpcClient_CardVoucherService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(rpcClient_CardVoucherService);

            //支付中心
            string payCenterUrl = ConfigurationManager.AppSettings["PayCenterUrl"];
            var rpcClient_PayCenterService = new Raven.Rpc.HttpProtocol.RpcHttpClient(payCenterUrl, timeout: 5000);
            rpcClient_PayCenterService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.PayCenter.Client.PayService.Init(rpcClient_PayCenterService);

            //满赠
            string incentiveUrl = ConfigurationManager.AppSettings["IncentiveUrl"];
            var rpcClient_incentiveService = new Raven.Rpc.HttpProtocol.RpcHttpClient(incentiveUrl, timeout: 5000);
            rpcClient_incentiveService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.Incentive.Service.Client.APIClient.Init(rpcClient_incentiveService);

            var rpcClient_CustomService = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["CustomUrl"], timeout: 5000);
            rpcClient_CustomService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Client.APIClient.Init(rpcClient_CustomService);

            // 第三方券服务 CouponThirdUrl
            var rpcClient_CouponThirdService = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["CouponThirdUrl"], timeout: 5000);
            rpcClient_CouponThirdService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            CouponThird.API.Client.CouponThirdAPIClient.Init(rpcClient_CouponThirdService);

            //团购
            var rpcClient_TuanService = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["TuanUrl"], timeout: 5000);
            rpcClient_TuanService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Tuan.Service.Client.APIClient.Init(rpcClient_TuanService);


            //优惠活动
            var rpcClient_HuiService = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["HuiUrl"], timeout: 5000);
            rpcClient_HuiService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.Promotion.Service.Client.APIClient.Init(rpcClient_HuiService);


            //礼品
            var rpcClient_GiftService = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["GiftUrl"], timeout: 5000);
            rpcClient_GiftService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Gift.Client.APIClient.Init(rpcClient_GiftService);

            //微信
            string opServiceUrl = System.Configuration.ConfigurationManager.AppSettings["OpService"];
            var opService = new Raven.Rpc.HttpProtocol.RpcHttpClient(opServiceUrl, timeout: 5000);
            opService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.OPService.Client.APIClient.Init(opService);

            string McOpenApiUrl = ConfigurationManager.AppSettings["OpenAPI"];
            //var mcOpenApi = new Raven.Rpc.HttpProtocol.RpcHttpClient((opServiceUrl), timeout: 60000);
            //mcOpenApi.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.Custom.WeiXin.McOpenApi.Init(McOpenApiUrl);
            Mc.Custom.ClientApp.Service.McOpenAPI.McOpenAPI10Client.Init(McOpenApiUrl);

            // 游戏
            string lotteryServiceUrl = ConfigurationManager.AppSettings["LotteryServiceUrl"];
            var lotteryServiceClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(lotteryServiceUrl, timeout: 5000);
            Mc.Lottery.Service.Client.APIClient.Init(lotteryServiceClient);

            // 商场服务
            string mallServiceUrl = ConfigurationManager.AppSettings["Service_MallService"];
            Mc.Mall.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(mallServiceUrl, timeout: 5000));

            // 车场服务SiteDomain_Park_API
            Mc.Park.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["SiteDomain_Park_API"], timeout: 5000));

            var parkClient_Service = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["ParkService_Url"], timeout: 5000);
            parkClient_Service.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.Park.Service.Client.ServiceClient.Init(parkClient_Service);
            //ParkService_Url

            // 付费会员
            var prcClient_vipService = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["VIP_API"], timeout: 5000);
            prcClient_vipService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.MemberPro.Service.Client.APIClient.Init(prcClient_vipService);

            //消息中心
            var msgClient_Service = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["MessageCenterService"], timeout: 5000);
            msgClient_Service.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.MessageCenter.Client.TemplateMessageService.Init(msgClient_Service);





            //消息中心2.0
            string MessageCenterV2ServiceUrl = ConfigurationManager.AppSettings["MessageCenterV2Service"];
            Mc.MessageCenter2.Client.MessageService.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(MessageCenterV2ServiceUrl, timeout: 5000));

            //BIAPI
            Custom.BIAPIClient.APIClient.Init(
                //ConfigurationManager.AppSettings["BI_API"],
                ConfigurationManager.AppSettings["BI_OpenAPI"],
                //new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["BI_API"], timeout: 150000),
                //new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["BI_OpenAPI"], timeout: 150000),
                //new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["CustomUrl"],timeout: 3000), 
                environmentType: int.Parse(Util.Config.EnvironmentType),
                biRequestConfigGetFunc: async (mallid, keys) =>
                {
                    var entitys = await Mc.Custom.ClientApp.Service.BIService.GetBIRequestConfigsAsync(mallid, keys);
                    if (entitys != null)
                    {
                        return entitys.Select(config =>
                        {
                            var _o = new Mc.Custom.BIAPIClient.ContractModel.BIRequestConfigModel()
                            {
                                Action = config.Action,
                                APIUrl = config.APIUrl,
                                APIId = config.APIID,
                                APIKey = config.APIKey,
                                APIType = config.APIType,
                                ProjectId = config.ProjectId,
                                MallId = config.MallID,
                                OtherData = config.OtherData,
                                SelectedGroups = config.SelectGroups.Select(o => new Mc.Custom.BIAPIClient.ContractModel.BIRequestConfigModel.BISelectedGroupsModel()
                                {
                                    Category = o.Category,
                                    Code = o.Code,
                                    Type = o.Type,
                                    Value = o.Value,
                                }).ToList()
                            };
                            if (config.SPLBIApp != null)
                            {
                                _o.SPLBIApp = new Mc.Custom.BIAPIClient.SPLBIApp()
                                {
                                    AppId = config.SPLBIApp.AppId,
                                    Secret = config.SPLBIApp.Secret,
                                    IV = config.SPLBIApp.IV,
                                    Version = config.SPLBIApp.Version,
                                };
                            }
                            return _o;
                        }).ToList();
                    }
                    return new List<Mc.Custom.BIAPIClient.ContractModel.BIRequestConfigModel>();
                });

            // InnerAuth_API
            MC.MPUser.IAuth.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["InnerAuth_API"], timeout: 5000));

            //MySQL初始化
            //Mc.Custom.MySQL.SQLClient.Init(System.Configuration.ConfigurationManager.ConnectionStrings["MySQL_ShoppingMall"].ConnectionString);

            string cmxServiceUrl = System.Configuration.ConfigurationManager.AppSettings["CMXService"];
            var cmxService = new Raven.Rpc.HttpProtocol.RpcHttpClient(cmxServiceUrl, timeout: 5000);
            cmxService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.CMX.Service.Client.APIClient.Init(cmxService);

            // oa
            OA.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["OAService"], timeout: 5000));

            // 内容管理
            Mc.Content.Service.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["ContentConfigService"], timeout: 5000));

            //消息中心-APP
            var msgClient_App_Service = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["MessageCenterService"], timeout: 5000);
            msgClient_App_Service.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.MessageCenter.Client.AppPushConsumerService.Init(msgClient_App_Service);

            //开放平台
            var OpenServiceUrl = ConfigurationManager.AppSettings["OpenService_Url"];
            var rpcClient_serviceOpen = new Raven.Rpc.HttpProtocol.RpcHttpClient(OpenServiceUrl, timeout: 5000);
            Mc.OpenPlatform.Service.Client.APIClient.Init(rpcClient_serviceOpen);
            Mc.Custom.OpenPlatformClient.APIClient.Init(rpcClient_serviceOpen);


            // 积分商城
            ShoppingMall.Service.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["ShoppingService_Url"], timeout: 5000));
            //直播间
            var liteAppService_Url = ConfigurationManager.AppSettings["LiteAppService_Url"];
            var liteAppService = new Raven.Rpc.HttpProtocol.RpcHttpClient(liteAppService_Url, timeout: 5000);
            LiteAppServiceClient.Init(liteAppService);

            MallCoo.CustomApi.Service.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["CustomService_Url"], timeout: 5000));
            //MallService2.0
            Mc.MallService.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["Service_MallService2.0"], timeout: 5000));

            Mallcoo.Fun.Service.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["FunService"], timeout: 5000));

            //IMSSend
            var imssend = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["IMSSend"], timeout: 5000);
            imssend.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.IMSSend.Client.ServiceClient.Init(imssend);
        }
    }
}
