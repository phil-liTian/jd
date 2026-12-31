using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Invite.MQ.Service.Util
{
    public class ServiceConfig
    {
        public static void Init()
        {
            //邀新
            Mc.Invite.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(Config.Invite_API));
            // 定制站点
            Mc.Custom.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(Config.CustomConfigService));
            // 营销中心
            Mc.AppStore.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(Config.AppStoreService));
            // 销控维保
            Mallcoo.PMS.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(Config.PMSService));
            Config.Init();
        }
    }
}
