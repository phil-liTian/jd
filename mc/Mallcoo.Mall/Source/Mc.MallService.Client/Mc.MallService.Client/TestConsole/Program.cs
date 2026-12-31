using Raven.Rpc.HttpProtocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestConsole
{
    class Program
    {
        static void Main(string[] args)
        {
            Mc.MallService.Client.APIClient.Init(new RpcHttpClient(baseUrl: "http://mall2.service-t.mallcoo.cn:8080"));

            var r1 = Mc.MallService.Client.APIClient.GetInstance.GetMallInfo(new Mc.MallService.ContractModel.Request.GetMallInfoRequest
            {
                MallID = 10008
            });

            var r2 = Mc.MallService.Client.APIClient.GetInstance.GetMallList(new Mc.MallService.ContractModel.Request.GetMallListRequest
            {
                MallIDList = new List<long> { 10008 },
                PageSize = 10,
                PageIndex = 1
            });
        }
    }
}
