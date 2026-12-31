using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.WeChat.Service.HostWins.Util
{
    public class ServiceConfig
    {
        public static void Init()
        {
            // 定制站点
            Mc.Custom.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["CustomConfigService"]));
        }
    }
}
