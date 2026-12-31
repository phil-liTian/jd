using Mc.MallCardHelper;
using Raven.Rpc.HttpProtocol.Tracing;
using System;
using System.Configuration;

namespace Mc.Invite.ClientApp.API.HostCore.Config
{
    public class ServiceConfig
    {
        public static void Init()
        {
            //UserCenterService
            string userServiceUrl = ConfigurationManager.AppSettings["UserCenterService"];
            var rpcClient_UserCenterService = new Raven.Rpc.HttpProtocol.RpcHttpClient(userServiceUrl, timeout: 60000);
            rpcClient_UserCenterService.OnRequest += RpcClient_UserCenterService_OnRequest;
            rpcClient_UserCenterService.OnResponse += RpcClient_UserCenterService_OnResponse;
            rpcClient_UserCenterService.OnError += RpcClient_UserCenterService_OnError;
            rpcClient_UserCenterService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.ClientUser.Service.Client.APIClient.Init(rpcClient_UserCenterService);

            //var rpcClient_ConsumService = new Raven.Rpc.HttpProtocol.RpcHttpClient(userServiceUrl, timeout: 60000);
            //rpcClient_ConsumService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            //Mc.Consume.Service.Client.APIClient.Init(rpcClient_ConsumService);

            //string faceServiceUrl = ConfigurationManager.AppSettings["UserCenterFaceService"];
            //Face.Service.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(faceServiceUrl));


            //var thirdMallcardClient = new Raven.Rpc.HttpProtocol.RpcHttpClient("");
            //thirdMallcardClient.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            //MallCardOutSideHelper.Init(thirdMallcardClient);


            string cardServiceUrl = ConfigurationManager.AppSettings["CardVoucherService"];
            var rpcClient_CardVoucherService = new Raven.Rpc.HttpProtocol.RpcHttpClient(cardServiceUrl);
            rpcClient_CardVoucherService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(rpcClient_CardVoucherService);

            //֧������
            //string payCenterUrl = ConfigurationManager.AppSettings["PayCenterUrl"];
            //var rpcClient_PayCenterService = new Raven.Rpc.HttpProtocol.RpcHttpClient(payCenterUrl);
            //rpcClient_PayCenterService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            //Mc.PayCenter.Client.PayService.Init(rpcClient_PayCenterService);

            //����
            string incentiveUrl = ConfigurationManager.AppSettings["IncentiveUrl"];
            var rpcClient_incentiveService = new Raven.Rpc.HttpProtocol.RpcHttpClient(incentiveUrl);
            rpcClient_incentiveService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.Incentive.Service.Client.APIClient.Init(rpcClient_incentiveService);

            //var rpcClient_CustomService = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["CustomUrl"]);
            //rpcClient_CustomService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            //Client.APIClient.Init(rpcClient_CustomService);

            // ������ȯ���� CouponThirdUrl
            //var rpcClient_CouponThirdService = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["CouponThirdUrl"]);
            //rpcClient_CouponThirdService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            //CouponThird.API.Client.CouponThirdAPIClient.Init(rpcClient_CouponThirdService);

            //�Ź�
            var rpcClient_TuanService = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["TuanUrl"]);
            rpcClient_TuanService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Tuan.Service.Client.APIClient.Init(rpcClient_TuanService);


            //�Żݻ
            //var rpcClient_HuiService = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["HuiUrl"]);
            //rpcClient_HuiService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            //Mc.Promotion.Service.Client.APIClient.Init(rpcClient_HuiService);


            //��Ʒ
            //var rpcClient_GiftService = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["GiftUrl"]);
            //rpcClient_GiftService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            //Gift.Client.APIClient.Init(rpcClient_GiftService);

            //΢��
            //string opServiceUrl = System.Configuration.ConfigurationManager.AppSettings["OpService"];
            //var opService = new Raven.Rpc.HttpProtocol.RpcHttpClient(opServiceUrl);
            //opService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            //Mc.OPService.Client.APIClient.Init(opService);

            //string McOpenApiUrl = ConfigurationManager.AppSettings["OpenAPI"];
            //var mcOpenApi = new Raven.Rpc.HttpProtocol.RpcHttpClient((opServiceUrl), timeout: 60000);
            //mcOpenApi.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            //Mc.Custom.WeiXin.McOpenApi.Init(McOpenApiUrl);

            // �°���Ϸ
            string FunService = ConfigurationManager.AppSettings["FunService"];
            var FunServiceClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(FunService);
            Mallcoo.Fun.Service.Client.APIClient.Init(FunServiceClient);

            // �̳�����
            //string mallServiceUrl = ConfigurationManager.AppSettings["Service_MallService"];
            //Mc.Mall.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(mallServiceUrl));

            // ��������SiteDomain_Park_API
            //Mc.Park.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["SiteDomain_Park_API"]));

            // ���ѻ�Ա
            //var prcClient_vipService = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["VIP_API"]);
            //prcClient_vipService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            //Mc.MemberPro.Service.Client.APIClient.Init(prcClient_vipService);

            //��Ϣ����
            // var msgClient_Service = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["MessageCenterService"]);
            // msgClient_Service.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            // Mc.MessageCenter.Client.TemplateMessageService.Init(msgClient_Service);
            // Mc.MessageCenter.Client.AppPushConsumerService.Init(msgClient_Service);

            //BIAPI
            //Custom.BIAPIClient.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["BI_API"], timeout: 150000), Util.Config.EnvironmentType);

            // InnerAuth_API
            //MC.MPUser.IAuth.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["InnerAuth_API"]));

            //MySQL��ʼ��
            //Mc.Custom.MySQL.SQLClient.Init(System.Configuration.ConfigurationManager.ConnectionStrings["MySQL_ShoppingMall"].ConnectionString);

            //string cmxServiceUrl = System.Configuration.ConfigurationManager.AppSettings["CMXService"];
            //var cmxService = new Raven.Rpc.HttpProtocol.RpcHttpClient(cmxServiceUrl);
            //cmxService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            //Mc.CMX.Service.Client.APIClient.Init(cmxService);

            // oa
            //OA.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["OAService"]));


            //��Ϣ����2.0
            string MessageCenterV2ServiceUrl = ConfigurationManager.AppSettings["MessageCenterV2Service"];
            Mc.MessageCenter2.Client.MessageService.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(MessageCenterV2ServiceUrl));



            //��΢
            var enterpriseRpc = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["Enterprise_Service"]);
            enterpriseRpc.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            AllAPIClient.EnterpriseAPIClient.Init(enterpriseRpc);


        }

        private static void RpcClient_UserCenterService_OnError(Exception ex, System.Net.Http.HttpRequestMessage request, Raven.Rpc.HttpProtocol.RpcContext rpcContext)
        {
            ;
        }

        private static void RpcClient_UserCenterService_OnResponse(System.Net.Http.HttpResponseMessage response, Raven.Rpc.HttpProtocol.RpcContext rpcContext)
        {
            ;
        }

        private static void RpcClient_UserCenterService_OnRequest(System.Net.Http.HttpRequestMessage request, Raven.Rpc.HttpProtocol.RpcContext rpcContext)
        {
            ;
        }
    }
}
