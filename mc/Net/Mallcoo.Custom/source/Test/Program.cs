using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Mc.Custom.Client;
using System.Runtime.Remoting.Messaging;

namespace Test
{
    class Program
    {
        static void Main(string[] args)
        {


            var ss = SetInt().Result;
                Task.Run(() => {
                    Console.WriteLine("Task.Run1:" +CallContext.LogicalGetData("aaa"));
                });

                Task.Run(() => {
                    Console.WriteLine("Task.Run2:" + CallContext.LogicalGetData("aaa"));
                });

                Task.Run(() => {
                    Console.WriteLine("Task.Run3:" + CallContext.LogicalGetData("aaa"));
                });
           
            

            

            Console.ReadKey();

            //var rpcClient = new Raven.Rpc.HttpProtocol.RpcHttpClient("http://custom.api-t.mallcoo.cn/", timeout: 60000);

            //APIClient.Init(rpcClient);

            //try
            //{
            //    var rs1 = APIClient.GetInstance.GetScanUrl(new Mc.Custom.ClientApp.Service.ContractModel.CustomRequest { MallID = 10051, Qrc = "test" });
            //    var rs2 = APIClient.GetInstance.GetMallExtentionConfigList(new Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest { MallID = 7, ConfigKey = "xxx" });
            //    var rs3 = APIClient.GetInstance.GetMallExtentionConfigList(new Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest { MallID = 7, ConfigKey = "xxx" });
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine(ex.ToString());
            //}
        }

        public async static Task<bool>  SetInt()
        {
            CallContext.LogicalSetData("aaa", 1000);
            await Task.Run(() => {
                Console.WriteLine("Task.Run0:"+ CallContext.LogicalGetData("aaa"));
            });
            return true;
        }
    }
}
