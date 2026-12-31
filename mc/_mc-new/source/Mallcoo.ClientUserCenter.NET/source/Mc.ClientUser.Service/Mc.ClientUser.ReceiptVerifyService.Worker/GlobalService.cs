namespace Mc.ClientUser.ReceiptVerifyService.Worker
{
    public class GlobalService
    {
        public static void Init()
        {
            Mc.Consume.Service.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(System.Configuration.ConfigurationManager.AppSettings["userservice"], timeout: 4000));
            //初始化消息中心服務端
            string messagecenterUrl = System.Configuration.ConfigurationManager.AppSettings["messagecenter"];
            //Mc.MessageCenter.Client.AppPushConsumerService.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(messagecenterUrl));
            Mc.MessageCenter.Client.Std.TemplateMessageService.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(messagecenterUrl));
            Mc.MessageCenter.Client.Std.AppPushConsumerService.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(messagecenterUrl));
            //3rd
            var rdclient = new Raven.Rpc.HttpProtocol.RpcHttpClient("", timeout: 10000);
            //rdclient.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.MallCardHelper.MallCardOutSideHelper.Init(rdclient);

            //初始化消息中心2服務端
            string messagecenter2Url = System.Configuration.ConfigurationManager.AppSettings["messagecenterV2"];
            //模板消息2初始化
            var rpcClient_templateMessage2 = new Raven.Rpc.HttpProtocol.RpcHttpClient(messagecenter2Url);
            //rpcClient_templateMessage2.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.MessageCenter2.Client.Std.MessageService.Init(rpcClient_templateMessage2);
        }
    }
}
