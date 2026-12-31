
using Mc.Park.Service.Client;


namespace Mallcoo.Park.ParkingSevice
{
    public class ServiceConfig
    {
        public static void Init()
        {
            //ApiService
            string parkServiceUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["ParkServiceUrl"];
            var rpcClient_ParkService = new Raven.Rpc.HttpProtocol.RpcHttpClient(parkServiceUrl);
            ServiceClient.Init(rpcClient_ParkService);

            // mallcoopayorderservice
            string mallcoopayOrderServiceUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["MallcoopayOrderServiceUrl"];
            var rpcClient_mallcoopayOrderService = new Raven.Rpc.HttpProtocol.RpcHttpClient(mallcoopayOrderServiceUrl);
            Mc.MallcooPayOrder.Service.Client.ServiceClient.Init(rpcClient_mallcoopayOrderService);
        } 
    }
}
