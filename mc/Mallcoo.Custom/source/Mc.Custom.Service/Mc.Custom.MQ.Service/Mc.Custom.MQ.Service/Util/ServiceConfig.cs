using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MQ.Service.Util
{
    public class ServiceConfig
    {
        public static void Init()
        {
            // 三方接口平台
            //发票中心服务
            Mc.InvoiceCenter.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["InvoiceCenterService"]));
            // 用户中心
            Mc.Consume.Service.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(Config.UserCenterServiceUrl));
            // 定制站点
            Mc.Custom.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(Config.CustomConfigService));
            // 商场基础服务
            Mc.Mall.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(Config.MallService));

            MallCoo.CustomApi.Service.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(Config.CustomV2Service));

            Config.Init();
            Mc.Custom.MP.Business.MQTaskBusiness.UseJsonSerializerSettings(settings =>
            {
                settings.DateFormatString = "yyyy-MM-dd HH:mm:ss";
            });
        }
    }
}
