
using System;

namespace Mc.Settlement.Service.Test
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello World!");

            //APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient("http://user.service-t.mallcoo.cn/", timeout: 10000000));
            //UserGetRequest request = new UserGetRequest()
            //{
            //    MallID = 10008,
            //    UID = 1777293
            //};
            //var res = APIClient.GetInstance.GetUserAsync(request).Result;



            //Raven.Rpc.HttpProtocol.RpcHttpClient client = new Raven.Rpc.HttpProtocol.RpcHttpClient("http://localhost:53660/");
            Mc.Settlement.Service.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient("http://settlement.service-t.mallcoo.cn/"));
            var refid = Guid.NewGuid().ToString();
            var preReturn = Mc.Settlement.Service.Client.APIClient.GetInstance.PreAsync(new ContractModel.PreUseRequest()
            {
                MallID = 10008,
                CashPlatformID = 1,
                CashBusinessID = 2,
                //CashPoolingID = 1,
                PreType = Enum.PreType.Occupy,
                RefID = refid,
                Amount = 100,
                OneBusRefID = "001",
                 ISPNO="111"
                //TwoBusRefID = "a001"
            }).Result;

            Console.WriteLine("预占用");
            Console.WriteLine("确认？");
            Console.Read();

            var ensureReturn = Mc.Settlement.Service.Client.APIClient.GetInstance.EnsureAsync(new ContractModel.EnsureUseRequest()
            {
                MallID = 10008,
                CashBusinessID =2,
                CashPlatformID = 1,
                //CashPoolingID = 1,
                RefID = refid,
                TransactionStatus = Enum.TransactionStatus.Commit

            }).Result;
            Console.WriteLine("占用");
        }
    }
}
