using Mc.MallCardHelper;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.InvoiceCenter.Service.HostWins.Util
{
    public class ServiceConfig
    {
        public static void Init()
        {
            // 三方接口平台
            MallCardOutSideHelper.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(""));

            string opServiceUrl = ConfigurationManager.AppSettings["OpService"];
             
            var opService = new Raven.Rpc.HttpProtocol.RpcHttpClient(opServiceUrl);
            OPService.Client.APIClient.Init(opService);
            // 项目服务
            Mc.Mall.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["MallService"]));
        }
    }
}
