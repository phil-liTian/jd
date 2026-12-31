namespace Mc.ClientUser.TaskService.Worker
{
    public class GlobalService
    {
        public static void Init()
        {
            //初始化消息中心服務端
            string messagecenterUrl = System.Configuration.ConfigurationManager.AppSettings["messagecenter"];
            //Mc.MessageCenter.Client.AppPushConsumerService.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(messagecenterUrl));
            Mc.MessageCenter.Client.Std.TemplateMessageService.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(messagecenterUrl));
            Mc.MessageCenter.Client.Std.AppPushConsumerService.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(messagecenterUrl));
            //3rd
            //string rdStr = System.Configuration.ConfigurationManager.AppSettings["3rdMallCard"];
            var rdclient = new Raven.Rpc.HttpProtocol.RpcHttpClient("", timeout: 5000);
            //rdclient.RegistTracing("ClientUser_TaskService", "用户中心开卡服务", System.Configuration.ConfigurationManager.AppSettings["EnvironmentType"]);
            MallCardHelper.MallCardOutSideHelper.Init(rdclient);

            //CardVoucherService
            string cardVoucherUrl = System.Configuration.ConfigurationManager.AppSettings["cardvoucherservice"];
            var rpcClient_CardVoucherService = new Raven.Rpc.HttpProtocol.RpcHttpClient(cardVoucherUrl);
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(rpcClient_CardVoucherService);

            //OPService
            string opUrl = System.Configuration.ConfigurationManager.AppSettings["opservice"];
            var rpcClient_OpService = new Raven.Rpc.HttpProtocol.RpcHttpClient(opUrl);
            //rpcClient_OpService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.OPService.Client.APIClient.Init(rpcClient_OpService);
            //Tmall
            var tmallserviceUrl = System.Configuration.ConfigurationManager.AppSettings["Tmallservice"];
            var rpcclient_Tmallservice = new Raven.Rpc.HttpProtocol.RpcHttpClient(tmallserviceUrl);
            //rpcclient_Tmallservice.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.TaobaoProxy.Client.APIClient.Init(rpcclient_Tmallservice);

            //集团crm.openapi10.mallcoo.cn
            var crm_Openapi10_URL = System.Configuration.ConfigurationManager.AppSettings["Crm_Openapi10_URL"];
            var groupCrm_Tmallservice = new Raven.Rpc.HttpProtocol.RpcHttpClient(crm_Openapi10_URL);
            Mc.CRM.Service.Client.APIClient.Init(groupCrm_Tmallservice);

            //初始化消息中心2服務端
            string messagecenter2Url = System.Configuration.ConfigurationManager.AppSettings["messagecenterV2"];
            //模板消息2初始化
            var rpcClient_templateMessage2 = new Raven.Rpc.HttpProtocol.RpcHttpClient(messagecenter2Url);
            //rpcClient_templateMessage2.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.MessageCenter2.Client.Std.MessageService.Init(rpcClient_templateMessage2);

            //OPService.WeixinCard
            string opWxCardUrl = System.Configuration.ConfigurationManager.AppSettings["wxOpservice"];
            var rpcClient_OpWxCardService = new Raven.Rpc.HttpProtocol.RpcHttpClient(opWxCardUrl);
            //rpcClient_OpWxCardService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.OPService.WeixinCard.Client.APIClient.Init(rpcClient_OpWxCardService);

            // 抖音OP初始化
            var douYinOpUrl = System.Configuration.ConfigurationManager.AppSettings["DouYinOpUrl"];
            Mc.ClientUser.DouyinOP.Client.ApiClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(douYinOpUrl, timeout: 5000));

            // 美团OP初始化
            var meiTuanOpUrl = System.Configuration.ConfigurationManager.AppSettings["MeiTuanOpUrl"];
            Mc.ClientUser.MeiTuanOP.Client.ApiClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(meiTuanOpUrl, timeout: 5000));
        }
    }
}
