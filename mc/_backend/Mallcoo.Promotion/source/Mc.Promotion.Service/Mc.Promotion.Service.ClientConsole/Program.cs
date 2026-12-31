using Mc.Promotion.Service.Client;
using Mc.Promotion.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Service.ClientConsole
{
    class Program
    {
        static void Main(string[] args)
        {
            string host = "http://localhost:9012/";
            var rpcHttpClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(host, timeout: 20000);
            rpcHttpClient.OnError += RpcHttpClient_OnError;
            APIClient.Init(rpcHttpClient);

            //Console.WriteLine(host);

            var result = APIClient.GetInstance.Test();

            var result3 = APIClient.GetInstance.TestAsync().Result;

            var r4=APIClient.GetInstance.GetCategoryList(new PromotionCategoryListRequest { MallID=10008,UsedForType=Mall.Enum.PromotionUsedForType.Activity});
            var r5 = APIClient.GetInstance.GetList(new PromotionListRequest { MallID = 10008, UsedForType = Mall.Enum.PromotionUsedForType.Activity });
            var r6 = APIClient.GetInstance.Get(new PromotionRequest { MallID = 10008,ID=r5.Data[0].ID });
            var a = 1;
            Console.ReadLine();
        }

        private static void RpcHttpClient_OnError(Exception ex, System.Net.Http.HttpRequestMessage request, Raven.Rpc.HttpProtocol.RpcContext rpcContext)
        {
            ;
        }
    }
}
